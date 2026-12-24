using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public interface IBikeRegistry
    {
        IReadOnlyList<BikeInstance> All { get; }
        event Action<BikeInstance> Added;
        event Action<BikeInstance> Moved;
        void Add(BikeInstance bike);
        void Move(BikeInstance bike, BikeZoneVolume zone, Vector3 position, Quaternion? rotation = null);
        int CountAt(BikeZoneVolume zone);
    }
}