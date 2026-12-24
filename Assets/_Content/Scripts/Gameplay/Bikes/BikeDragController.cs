using System;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.GameZones;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeDragController : IStartable, ITickable, IDisposable
    {
        private readonly BikeZoneRig _rig;
        private readonly ZoneCameraRig _cameraRig;
        private readonly IBikePlacementService _placement;
        private readonly IPointerPlaneProjector _projector;
        private readonly BikeGhostView _ghost;
        private readonly IWorldInteractionGate _gate;
        private readonly IZoneLockService _locks;
        private readonly IPointerDragState _dragState;
        private readonly IGameFlowService _flow;
        private readonly GameController _input;

        private BikeInstance _bike;
        private IDisposable _zoneLock;

        public BikeDragController(BikeZoneRig rig, ZoneCameraRig cameraRig, IBikePlacementService placement,
            BikeGhostView ghost, IWorldInteractionGate gate, IZoneLockService locks,
            IPointerDragState dragState, IGameFlowService flow, GameController input, IPointerPlaneProjector projector)
        {
            _rig = rig;
            _cameraRig = cameraRig;
            _placement = placement;
            _ghost = ghost;
            _gate = gate;
            _locks = locks;
            _dragState = dragState;
            _flow = flow;
            _input = input;
            _projector = projector;
        }

        public void Start()
        {
            _input.Controll.Action.started += OnPressed;
            _input.Controll.Action.canceled += OnReleased;
        }

        public void Dispose()
        {
            _input.Controll.Action.started -= OnPressed;
            _input.Controll.Action.canceled -= OnReleased;
            Cancel();
        }

        public void Tick()
        {
            if (_bike == null)
                return;

            if (!_gate.CanInteract(ZoneId.Workbench) || !TryGetPoint(out var point))
            {
                Cancel();
                return;
            }

            _ghost.Move(point);
            _rig.Highlighter?.SetHovered(_placement.Resolve(_bike, point));
        }

        private void OnPressed(InputAction.CallbackContext context)
        {
            if (_bike != null || !_gate.CanInteract(ZoneId.Workbench))
                return;
            
            var camera = GetCamera();
            if (camera == null || !TryPick(camera, out var bike) || !TryGetPoint(out var point))
                return;

            _bike = bike;
            _zoneLock = _locks.Lock();
            _dragState.Begin();
            _ghost.Show(point);
            _rig.Highlighter?.Show(_placement.GetAvailableZones(bike));
            _rig.Highlighter?.SetHovered(_placement.Resolve(bike, point));
        }

        private void OnReleased(InputAction.CallbackContext context)
        {
            if (_bike == null)
                return;

            if (_flow.State == GameState.Playing && TryGetPoint(out var point))
            {
                var volume = _placement.Resolve(_bike, point);
                if (volume != null)
                    _placement.Place(_bike, volume, point);
            }

            Cancel();
        }

        private void Cancel()
        {
            _bike = null;
            _ghost.Hide();
            _rig.Highlighter?.Hide();
            _dragState.End();
            _zoneLock?.Dispose();
            _zoneLock = null;
        }

        private Camera GetCamera()
        {
            var brain = _cameraRig.Brain;
            return brain == null ? null : brain.OutputCamera;
        }

        private bool TryPick(Camera camera, out BikeInstance bike)
        {
            bike = null;
            var mouse = Mouse.current;
            if (mouse == null)
                return false;

            var ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            if (!Physics.Raycast(ray, out var hit, _rig.PickDistance, _rig.BikeMask))
                return false;

            bike = hit.collider.GetComponentInParent<BikeInstance>();
            return bike != null;
        }

        private bool TryGetPoint(out Vector3 point) => _projector.TryProject(_rig.FloorHeight, out point);
    }
}