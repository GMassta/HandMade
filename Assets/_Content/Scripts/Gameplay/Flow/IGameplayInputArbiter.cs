using System;

namespace _Content.Scripts.Gameplay.Flow
{
    public interface IGameplayInputArbiter
    {
        IDisposable Block();
    }
}