using System;
using _Content.Scripts.Gameplay.Bikes;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class WorkbenchInspectClickHandler : IStartable, ITickable, IDisposable
    {
        private const float MoveThreshold = 6f;
        private const float TimeThreshold = 0.35f;

        private readonly GameController _input;
        private readonly IWorldInteractionGate _gate;
        private readonly IWorkbenchCameraModeService _mode;
        private readonly IPointerPlaneProjector _projector;
        private readonly BikeZoneRig _rig;

        private Vector2 _pressPosition;
        private float _pressTime;
        private bool _candidate;

        public WorkbenchInspectClickHandler(GameController input, IWorldInteractionGate gate,
            IWorkbenchCameraModeService mode, IPointerPlaneProjector projector, BikeZoneRig rig)
        {
            _input = input;
            _gate = gate;
            _mode = mode;
            _projector = projector;
            _rig = rig;
        }

        public void Start()
        {
            _input.Controll.Action.started += OnPressed;
            _input.Controll.Action.canceled += OnReleased;
            _input.Controll.Alternative.started += OnOrbitStarted;
        }

        public void Dispose()
        {
            _input.Controll.Action.started -= OnPressed;
            _input.Controll.Action.canceled -= OnReleased;
            _input.Controll.Alternative.started -= OnOrbitStarted;
        }

        public void Tick()
        {
            if (!_candidate)
                return;

            var mouse = Mouse.current;
            if (mouse == null ||
                (mouse.position.ReadValue() - _pressPosition).sqrMagnitude > MoveThreshold * MoveThreshold ||
                Time.unscaledTime - _pressTime > TimeThreshold)
                _candidate = false;
        }

        private void OnPressed(InputAction.CallbackContext context)
        {
            _candidate = _gate.CanInteract(ZoneId.Workbench) && _mode.Mode == WorkbenchCameraMode.Overview;
            if (!_candidate)
                return;

            var mouse = Mouse.current;
            if (mouse == null)
            {
                _candidate = false;
                return;
            }

            _pressPosition = mouse.position.ReadValue();
            _pressTime = Time.unscaledTime;
        }

        private void OnOrbitStarted(InputAction.CallbackContext context) => _candidate = false;

        private void OnReleased(InputAction.CallbackContext context)
        {
            if (!_candidate)
                return;

            _candidate = false;

            if (!_gate.CanInteract(ZoneId.Workbench) || !_projector.TryProject(_rig.FloorHeight, out var point))
                return;

            var area = _rig.WorkArea;
            if (area == null || !area.Contains(point))
                return;

            _mode.EnterInspect();
        }
    }
}