using UnityEngine;

namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IPointerPlaneProjector
    {
        bool TryProject(float height, out Vector3 point);
    }
}