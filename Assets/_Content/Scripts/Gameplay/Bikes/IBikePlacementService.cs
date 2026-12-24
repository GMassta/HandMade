using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public interface IBikePlacementService
    {
        IReadOnlyList<BikeZoneVolume> GetAvailableZones(BikeInstance bike);
        void Place(BikeInstance bike, BikeZoneVolume volume, Vector3 point);
        bool HasCapacity(BikeZoneVolume volume, BikeInstance bike);
        BikeZoneVolume Resolve(BikeInstance bike, Vector3 point);
        Pose GetSpawnPose(BikeZoneVolume volume);
    }
}