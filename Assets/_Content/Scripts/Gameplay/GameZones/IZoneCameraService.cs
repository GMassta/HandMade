using System;

namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IZoneCameraService
    {
        ZoneId CurrentZone { get; }
        event Action<ZoneId> ZoneChanged;
        void SwitchTo(ZoneId zone);
    }
}