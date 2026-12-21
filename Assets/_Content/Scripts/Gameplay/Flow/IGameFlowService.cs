using System;

namespace _Content.Scripts.Gameplay.Flow
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver
    }

    public interface IGameFlowService
    {
        GameState State { get; }
        event Action<GameState> StateChanged;
        void Pause();
        void Resume();
        void Finish();
    }
}