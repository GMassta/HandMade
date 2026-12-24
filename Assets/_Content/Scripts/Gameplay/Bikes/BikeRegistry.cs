using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeRegistry : IBikeRegistry
    {
        private readonly List<BikeInstance> _bikes = new();

        public IReadOnlyList<BikeInstance> All => _bikes;
        public event Action<BikeInstance> Added;
        public event Action<BikeInstance> Moved;

        public void Add(BikeInstance bike)
        {
            if (bike == null || _bikes.Contains(bike))
                return;

            _bikes.Add(bike);
            Added?.Invoke(bike);
        }

        public void Move(BikeInstance bike, BikeZoneVolume zone, Vector3 position, Quaternion? rotation = null)
        {
            if (bike == null || !_bikes.Contains(bike))
                return;

            bike.Place(zone, position, rotation);
            Moved?.Invoke(bike);
        }
        
        public int CountAt(BikeZoneVolume zone)
        {
            var count = 0;
            foreach (var bike in _bikes)
            {
                if (bike.Zone == zone)
                    count++;
            }

            return count;
        }
    }
}