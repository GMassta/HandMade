using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class WorkbenchZoomInputHandler : ITickable
    {
        private readonly ZoneDragRig _rig;
        private readonly IZoneCameraService _zones;
        private readonly IWorkbenchCameraModeService _mode;
        private readonly GameController _input;

        public WorkbenchZoomInputHandler(ZoneDragRig rig, IZoneCameraService zones,
            IWorkbenchCameraModeService mode, GameController input)
        {
            _rig = rig;
            _zones = zones;
            _mode = mode;
            _input = input;
        }

        public void Tick()
        {
            if (_zones.CurrentZone != ZoneId.Workbench || _mode.Mode != WorkbenchCameraMode.Inspect)
                return;

            var delta = _input.Controll.Zoom.ReadValue<float>();
            if (delta != 0f)
                _rig.ApplyZoom(delta);
        }
    }
}