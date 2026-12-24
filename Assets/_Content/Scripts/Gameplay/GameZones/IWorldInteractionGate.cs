namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IWorldInteractionGate
    {
        bool CanInteract(ZoneId zone);
    }
}