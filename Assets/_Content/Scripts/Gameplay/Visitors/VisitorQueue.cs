using System.Collections.Generic;

namespace _Content.Scripts.Gameplay.Visitors
{
    public sealed class VisitorQueue : IVisitorQueue
    {
        private readonly ICharacterSelector _selector;
        private readonly Queue<CharacterDefinition> _pending = new();

        public VisitorQueue(ICharacterSelector selector) => _selector = selector;

        public int Count => _pending.Count;

        public void Enqueue(CharacterDefinition character)
        {
            if (character == null)
                return;

            _pending.Enqueue(character);
        }

        public void EnqueueRandom(CharacterPoolDefinition pool) => Enqueue(_selector.Pick(pool));

        public bool TryDequeue(out CharacterDefinition character)
        {
            character = null;
            if (_pending.Count == 0)
                return false;

            character = _pending.Dequeue();
            return true;
        }
    }
}