using System;
using Core.Ui;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneDragInputHandler : IStartable, ITickable, IDisposable
    {
        private readonly ZoneDragRig _rig;
        private readonly IZoneCameraService _zones;
        private readonly GameController _input;
        private readonly IUiPointerFilter _pointer;
        private readonly IDragCursorService _cursor;
        private readonly IPointerDragState _dragState;
        private bool _dragging;

        public ZoneDragInputHandler(ZoneDragRig rig, IZoneCameraService zones, GameController input,
            IUiPointerFilter pointer, IDragCursorService cursor, IPointerDragState dragState)
        {
            _rig = rig;
            _zones = zones;
            _input = input;
            _cursor = cursor;
            _pointer = pointer;
            _dragState = dragState;
        }

        public void Start()
        {
            _input.Controll.Alternative.started += OnDragStarted;
            _input.Controll.Alternative.canceled += OnDragCanceled;
            _zones.ZoneChanged += OnZoneChanged;
        }


        public void Dispose()
        {
            _input.Controll.Alternative.started -= OnDragStarted;
            _input.Controll.Alternative.canceled -= OnDragCanceled;
            _zones.ZoneChanged -= OnZoneChanged;
            _cursor.Release();
        }
        
        public void Tick()
        {
            if (_dragging && _dragState.IsDragging)
            {
                _dragging = false;
                _cursor.Release();
            }

            if (!_dragging || _zones.CurrentZone != ZoneId.Workbench)
                return;

            var delta = _input.Controll.Look.ReadValue<Vector2>();

            if (delta.sqrMagnitude > 0f)
                _rig.ApplyDelta(delta);
        }
        
        private void OnZoneChanged(ZoneId zone)
        {
            _dragging = false;
            _cursor.Release();
        }

        private void OnDragStarted(InputAction.CallbackContext context)
        {
            _dragging = _zones.CurrentZone == ZoneId.Workbench && !_dragState.IsDragging && !_pointer.IsOverUi();
            if (_dragging)
                _cursor.Capture();
        }

        private void OnDragCanceled(InputAction.CallbackContext context)
        {
            _dragging = false;
            _cursor.Release();
        }
    }
}