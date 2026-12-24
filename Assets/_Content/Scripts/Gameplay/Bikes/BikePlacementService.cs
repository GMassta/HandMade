using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikePlacementService : IBikePlacementService
    {
        private readonly BikeZoneRig _rig;
        private readonly IBikeRegistry _registry;
        
        private const int SpawnAttempts = 24;

        private readonly List<BikeZoneVolume> _sorted = new();
        private readonly List<BikeZoneVolume> _available = new();
        private bool _sortedReady;

        public BikePlacementService(BikeZoneRig rig, IBikeRegistry registry)
        {
            _rig = rig;
            _registry = registry;
        }

        public bool HasCapacity(BikeZoneVolume volume, BikeInstance bike)
        {
            if (volume == null)
                return false;

            var occupied = _registry.CountAt(volume);
            if (bike != null && bike.Zone == volume)
                occupied--;

            return occupied < volume.Capacity;
        }

        public BikeZoneVolume Resolve(BikeInstance bike, Vector3 point)
        {
            EnsureSorted();

            foreach (var zone in _sorted)
            {
                if (zone.Contains(point) && HasCapacity(zone, bike))
                    return zone;
            }

            return null;
        }

        public void Place(BikeInstance bike, BikeZoneVolume volume, Vector3 point)
        {
            if (bike == null || volume == null)
                return;

            if (volume.TryGetFixedPose(_rig.FloorHeight, out var position, out var rotation))
            {
                _registry.Move(bike, volume, position, rotation);
                return;
            }

            _registry.Move(bike, volume, volume.Clamp(point, _rig.FloorHeight));
        }
        
        public IReadOnlyList<BikeZoneVolume> GetAvailableZones(BikeInstance bike)
        {
            EnsureSorted();
            _available.Clear();

            foreach (var zone in _sorted)
            {
                if (HasCapacity(zone, bike))
                    _available.Add(zone);
            }

            return _available;
        }
        
        public Pose GetSpawnPose(BikeZoneVolume volume)
        {
            if (volume.TryGetFixedPose(_rig.FloorHeight, out var position, out var rotation))
                return new Pose(position, rotation);

            var bounds = volume.Bounds;

            for (var i = 0; i < SpawnAttempts; i++)
            {
                var candidate = new Vector3(
                    Random.Range(bounds.min.x, bounds.max.x),
                    _rig.FloorHeight,
                    Random.Range(bounds.min.z, bounds.max.z));

                if (IsFree(volume, candidate))
                    return new Pose(candidate, Quaternion.identity);
            }

            return new Pose(new Vector3(bounds.center.x, _rig.FloorHeight, bounds.center.z), Quaternion.identity);
        }

        private bool IsFree(BikeZoneVolume volume, Vector3 point)
        {
            var sqrSpacing = volume.Spacing * volume.Spacing;

            foreach (var bike in _registry.All)
            {
                if (bike.Zone != volume)
                    continue;

                var offset = bike.transform.position - point;
                offset.y = 0f;

                if (offset.sqrMagnitude < sqrSpacing)
                    return false;
            }

            return true;
        }

        private void EnsureSorted()
        {
            if (_sortedReady)
                return;

            _sorted.Clear();
            foreach (var zone in _rig.Zones)
            {
                if (zone != null)
                    _sorted.Add(zone);
            }

            _sorted.Sort((a, b) => b.Priority.CompareTo(a.Priority));
            _sortedReady = true;
        }
    }
}