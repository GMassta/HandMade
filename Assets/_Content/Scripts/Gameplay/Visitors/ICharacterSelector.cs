namespace _Content.Scripts.Gameplay.Visitors
{
    public interface ICharacterSelector
    {
        bool IsEligible(CharacterDefinition character, CharacterPoolDefinition pool);
        CharacterDefinition Pick(CharacterPoolDefinition pool);
    }
}