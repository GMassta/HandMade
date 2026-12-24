using System;

namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IWorldInteractionLock
    {
        bool IsLocked { get; }
        IDisposable Lock();
    }
}