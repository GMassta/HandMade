using System;

namespace _Content.Scripts.Utils
{
    public sealed class ReasonGate
    {
        private int _count;

        public event Action<bool> Changed;

        public bool IsBlocked => _count > 0;

        public IDisposable Enter()
        {
            _count++;
            if (_count == 1)
                Changed?.Invoke(true);

            return new Token(this);
        }

        public void Reset()
        {
            if (_count == 0)
                return;

            _count = 0;
            Changed?.Invoke(false);
        }

        private void Release()
        {
            if (_count == 0)
                return;

            _count--;
            if (_count == 0)
                Changed?.Invoke(false);
        }

        private sealed class Token : IDisposable
        {
            private ReasonGate _owner;

            public Token(ReasonGate owner) => _owner = owner;

            public void Dispose()
            {
                if (_owner == null)
                    return;

                _owner.Release();
                _owner = null;
            }
        }
    }
}