using _Content.Scripts.Gameplay.Flow;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class WorldInteractionGate : IWorldInteractionGate
    {
        private readonly IZoneCameraService _zones;
        private readonly IZoneSettleService _settle;
        private readonly IGameFlowService _flow;
        private readonly IUiPointerFilter _pointer;
        private readonly IWorldInteractionLock _interaction;

        public WorldInteractionGate(IZoneCameraService zones, IZoneSettleService settle,
            IGameFlowService flow, IUiPointerFilter pointer, IWorldInteractionLock interaction)
        {
            _zones = zones;
            _settle = settle;
            _flow = flow;
            _pointer = pointer;
            _interaction = interaction;
        }

        public bool CanInteract(ZoneId zone) =>
            _flow.State == GameState.Playing &&
            _zones.CurrentZone == zone &&
            _settle.IsSettled &&
            !_interaction.IsLocked &&
            !_pointer.IsOverUi();
    }
}