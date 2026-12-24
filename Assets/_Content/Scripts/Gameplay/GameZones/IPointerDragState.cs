namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IPointerDragState
    {
        bool IsDragging { get; }
        void Begin();
        void End();
    }
}