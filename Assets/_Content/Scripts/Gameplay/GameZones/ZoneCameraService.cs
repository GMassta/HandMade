using System;
using Unity.Cinemachine;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneCameraService : IZoneCameraService, IStartable
    {
        private const int ActivePriority = 10;
        private const int IdlePriority = 0;

        private static readonly ZoneId[] AllZones = { ZoneId.Entrance, ZoneId.Workbench, ZoneId.Storage };

        private readonly IZoneLockService _locks;
        private readonly ZoneCameraRig _rig;
        private ZoneId? _active;

        public ZoneId CurrentZone => _active ?? ZoneId.Entrance;
        public event Action<ZoneId> ZoneChanged;

        public ZoneCameraService(ZoneCameraRig rig, IZoneLockService locks)
        {
            _rig = rig;
            _locks = locks;
        }

        public void Start() => SwitchTo(ZoneId.Entrance);

        public void SwitchTo(ZoneId zone)
        {
            if (_locks.IsLocked)
                return;
            
            if (_active == zone)
                return;

            foreach (var value in AllZones)
                _rig.Get(value).Priority = value == zone ? ActivePriority : IdlePriority;

            ResetLook(zone);
            _active = zone;
            ZoneChanged?.Invoke(zone);
        }

        private void ResetLook(ZoneId zone)
        {
            if (!_rig.Get(zone).TryGetComponent<CinemachinePanTilt>(out var panTilt))
                return;

            panTilt.PanAxis.Value = panTilt.PanAxis.Center;
            panTilt.TiltAxis.Value = panTilt.TiltAxis.Center;
        }
    }
}