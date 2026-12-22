using UnityEngine;
using UnityEngine.InputSystem;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class DragCursorService : IDragCursorService
    {
        private Vector2 _savedPosition;
        private bool _captured;

        public void Capture()
        {
            var mouse = Mouse.current;
            if (_captured || mouse == null)
                return;

            _savedPosition = mouse.position.ReadValue();
            _captured = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void Release()
        {
            if (!_captured)
                return;

            _captured = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            var mouse = Mouse.current;
            if (mouse != null)
                mouse.WarpCursorPosition(_savedPosition);
        }
    }
}