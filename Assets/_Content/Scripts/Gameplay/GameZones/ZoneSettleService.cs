namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneSettleService : IZoneSettleService
    {
        private readonly ZoneCameraRig _rig;
        private readonly IZoneCameraService _zones;

        public ZoneSettleService(ZoneCameraRig rig, IZoneCameraService zones)
        {
            _rig = rig;
            _zones = zones;
        }

        public bool IsSettled
        {
            get
            {
                var brain = _rig.Brain;
                if (brain == null)
                    return true;

                return !brain.IsBlending && ReferenceEquals(brain.ActiveVirtualCamera, _rig.Get(_zones.CurrentZone));
            }
        }
    }
}