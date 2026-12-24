using System;
using _Content.Scripts.Utils;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneLockService : IZoneLockService
    {
        private readonly ReasonGate _gate = new();

        public bool IsLocked => _gate.IsBlocked;

        public IDisposable Lock() => _gate.Enter();
        
        public event Action<bool> Changed
        {
            add => _gate.Changed += value;
            remove => _gate.Changed -= value;
        }
    }
}