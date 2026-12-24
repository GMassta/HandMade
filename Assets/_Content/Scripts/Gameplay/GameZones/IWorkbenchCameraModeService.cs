using System;

namespace _Content.Scripts.Gameplay.GameZones
{
    public interface IWorkbenchCameraModeService
    {
        WorkbenchCameraMode Mode { get; }
        event Action<WorkbenchCameraMode> ModeChanged;
        void EnterInspect();
        void ExitInspect();
    }
}