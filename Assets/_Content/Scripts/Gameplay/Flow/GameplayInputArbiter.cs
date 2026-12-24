using System;
using _Content.Scripts.Utils;

namespace _Content.Scripts.Gameplay.Flow
{
    public sealed class GameplayInputArbiter : IGameplayInputArbiter, IDisposable
    {
        private readonly GameController _input;
        private readonly ReasonGate _gate = new();

        public GameplayInputArbiter(GameController input)
        {
            _input = input;
            _gate.Changed += Apply;
        }

        public IDisposable Block() => _gate.Enter();

        public void Dispose()
        {
            _gate.Changed -= Apply;
            _gate.Reset();
            _input.Controll.Disable();
        }

        private void Apply(bool blocked)
        {
            if (blocked)
                _input.Controll.Disable();
            else
                _input.Controll.Enable();
        }
    }
}