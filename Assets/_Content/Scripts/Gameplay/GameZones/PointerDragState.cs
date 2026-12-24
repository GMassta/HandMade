namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class PointerDragState : IPointerDragState
    {
        public bool IsDragging { get; private set; }

        public void Begin() => IsDragging = true;

        public void End() => IsDragging = false;
    }
}