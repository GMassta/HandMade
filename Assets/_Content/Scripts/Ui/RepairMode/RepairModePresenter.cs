using System.Threading;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.RepairMode
{
    public sealed class RepairModePresenter : PresenterBase<IRepairModeView>, INonModalPopupPresenter
    {
        public const string WindowId = "RepairMode";

        private readonly IWorkbenchCameraModeService _mode;

        public RepairModePresenter(IWorkbenchCameraModeService mode) => _mode = mode;

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.ExitRequested += OnExitRequested;
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.ExitRequested -= OnExitRequested;
            return base.HideAsync(ct);
        }

        private void OnExitRequested() => _mode.ExitInspect();
    }
}