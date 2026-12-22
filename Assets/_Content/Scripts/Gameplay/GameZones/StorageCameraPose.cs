using System;
using UnityEngine;

namespace _Content.Scripts.Gameplay.GameZones
{
    [Serializable]
    public struct StorageCameraPose
    {
        public string Name;
        public float Yaw;
        public float Pitch;
        public Vector3 Offset;
    }
}