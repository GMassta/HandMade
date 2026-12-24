using System;
using _Content.Scripts.Gameplay.Flow;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class WorkbenchCameraModeService : IWorkbenchCameraModeService, IStartable, IDisposable
    {
        private readonly ZoneDragRig _rig;
        private readonly IZoneCameraService _zones;
        private readonly IZoneLockService _locks;
        private readonly IWorldInteractionLock _interaction;
        private readonly IGameFlowService _flow;

        private IDisposable _zoneLock;
        private IDisposable _interactionLock;

        public WorkbenchCameraMode Mode { get; private set; } = WorkbenchCameraMode.Overview;
        public event Action<WorkbenchCameraMode> ModeChanged;

        public WorkbenchCameraModeService(ZoneDragRig rig, IZoneCameraService zones, IZoneLockService locks,
            IWorldInteractionLock interaction, IGameFlowService flow)
        {
            _rig = rig;
            _zones = zones;
            _locks = locks;
            _interaction = interaction;
            _flow = flow;
        }

        public void Start()
        {
            _zones.ZoneChanged += OnZoneChanged;
            _flow.StateChanged += OnStateChanged;
        }

        public void Dispose()
        {
            _zones.ZoneChanged -= OnZoneChanged;
            _flow.StateChanged -= OnStateChanged;
            Release();
        }

        public void EnterInspect()
        {
            if (Mode == WorkbenchCameraMode.Inspect || _zones.CurrentZone != ZoneId.Workbench)
                return;

            Mode = WorkbenchCameraMode.Inspect;
            _zoneLock = _locks.Lock();
            _interactionLock = _interaction.Lock();
            _rig.SetMode(Mode, false);
            ModeChanged?.Invoke(Mode);
        }

        public void ExitInspect()
        {
            if (Mode == WorkbenchCameraMode.Overview)
                return;

            Mode = WorkbenchCameraMode.Overview;
            Release();
            _rig.SetMode(Mode, false);
            ModeChanged?.Invoke(Mode);
        }

        private void OnZoneChanged(ZoneId zone)
        {
            Release();

            if (Mode == WorkbenchCameraMode.Overview)
            {
                if (zone == ZoneId.Workbench)
                    _rig.ResetToDefault();

                return;
            }

            Mode = WorkbenchCameraMode.Overview;
            _rig.SetMode(Mode, true);
            ModeChanged?.Invoke(Mode);
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
                ExitInspect();
        }

        private void Release()
        {
            _zoneLock?.Dispose();
            _zoneLock = null;
            _interactionLock?.Dispose();
            _interactionLock = null;
        }
    }
}