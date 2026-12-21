using System;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Flow
{
    public sealed class GameplayInputGate : IStartable, IDisposable
    {
        private readonly IGameFlowService _flow;
        private readonly GameController _input;

        public GameplayInputGate(IGameFlowService flow, GameController input)
        {
            _flow = flow;
            _input = input;
        }

        public void Start()
        {
            _flow.StateChanged += Apply;
            Apply(_flow.State);
        }

        public void Dispose()
        {
            _flow.StateChanged -= Apply;
            _input.Controll.Enable();
        }

        private void Apply(GameState state)
        {
            if (state == GameState.Playing)
                _input.Controll.Enable();
            else
                _input.Controll.Disable();
        }
    }
}