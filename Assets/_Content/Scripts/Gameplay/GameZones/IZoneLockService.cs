using System;

namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IZoneLockService
    {
        event Action<bool> Changed;
        
        bool IsLocked { get; }
        IDisposable Lock();
    }
}