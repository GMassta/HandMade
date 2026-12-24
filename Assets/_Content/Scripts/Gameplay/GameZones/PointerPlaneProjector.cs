using UnityEngine;
using UnityEngine.InputSystem;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class PointerPlaneProjector : IPointerPlaneProjector
    {
        private readonly ZoneCameraRig _rig;

        public PointerPlaneProjector(ZoneCameraRig rig) => _rig = rig;

        public bool TryProject(float height, out Vector3 point)
        {
            point = default;

            var brain = _rig.Brain;
            var mouse = Mouse.current;
            if (brain == null || mouse == null)
                return false;

            var camera = brain.OutputCamera;
            if (camera == null)
                return false;

            var ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            var plane = new Plane(Vector3.up, new Vector3(0f, height, 0f));
            if (!plane.Raycast(ray, out var distance))
                return false;

            point = ray.GetPoint(distance);
            return true;
        }
    }
}