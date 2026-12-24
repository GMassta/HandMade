using System;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Flow
{
    public sealed class GameplayInputGate : IStartable, IDisposable
    {
        private readonly IGameFlowService _flow;
        private readonly IGameplayInputArbiter _arbiter;
        private IDisposable _block;

        public GameplayInputGate(IGameFlowService flow, IGameplayInputArbiter arbiter)
        {
            _flow = flow;
            _arbiter = arbiter;
        }

        public void Start()
        {
            _flow.StateChanged += Apply;
            Apply(_flow.State);
        }

        public void Dispose()
        {
            _flow.StateChanged -= Apply;
            _block?.Dispose();
            _block = null;
        }

        private void Apply(GameState state)
        {
            if (state == GameState.Playing)
            {
                _block?.Dispose();
                _block = null;
                return;
            }

            _block ??= _arbiter.Block();
        }
    }
}