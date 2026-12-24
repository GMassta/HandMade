namespace _Content.Scripts.Gameplay.Visitors
{
    public interface IVisitorQueue
    {
        int Count { get; }
        void Enqueue(CharacterDefinition character);
        void EnqueueRandom(CharacterPoolDefinition pool);
        bool TryDequeue(out CharacterDefinition character);
    }
}