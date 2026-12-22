using System;

namespace _Content.Scripts.Gameplay.GameZones
{
    [Serializable]
    public sealed class StorageEdgeSettings
    {
        public float BandWidth = 0.08f;
        public float RepeatDelay = 0.35f;
        public float Hysteresis = 0.02f;
    }
}