using System;

namespace _Content.Scripts.Gameplay.Flow
{
    public sealed class GameFlowService : IGameFlowService
    {
        public GameState State { get; private set; } = GameState.Playing;
        public event Action<GameState> StateChanged;

        public void Pause()
        {
            if (State != GameState.Playing)
                return;

            SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State != GameState.Paused)
                return;

            SetState(GameState.Playing);
        }

        public void Finish()
        {
            if (State == GameState.GameOver)
                return;

            SetState(GameState.GameOver);
        }

        private void SetState(GameState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}