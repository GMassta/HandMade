using System;
using _Content.Scripts.Utils;
using Core.Utils;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class WorldInteractionLock : IWorldInteractionLock
    {
        private readonly ReasonGate _gate = new();

        public bool IsLocked => _gate.IsBlocked;

        public IDisposable Lock() => _gate.Enter();
    }
}