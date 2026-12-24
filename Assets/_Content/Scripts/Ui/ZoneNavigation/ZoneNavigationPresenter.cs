using System.Threading;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.ZoneNavigation
{
    public sealed class ZoneNavigationPresenter : PresenterBase<IZoneNavigationView>, INonModalPopupPresenter
    {
        public const string WindowId = "ZoneNavigation";

        private readonly IZoneCameraService _zones;
        private readonly IZoneLockService _locks;
        private readonly IGameFlowService _flow;

        public ZoneNavigationPresenter(IZoneCameraService zones, IZoneLockService locks, IGameFlowService flow)
        {
            _zones = zones;
            _locks = locks;
            _flow = flow;
        }

        public override async UniTask ShowAsync(CancellationToken ct = default)
        {
            View.ZoneRequested += OnZoneRequested;
            _zones.ZoneChanged += OnZoneChanged;
            _locks.Changed += OnLockChanged;
            _flow.StateChanged += OnStateChanged;

            await base.ShowAsync(ct);

            View.SetCurrent(_zones.CurrentZone);
            Refresh();
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.ZoneRequested -= OnZoneRequested;
            _zones.ZoneChanged -= OnZoneChanged;
            _locks.Changed -= OnLockChanged;
            _flow.StateChanged -= OnStateChanged;
            return base.HideAsync(ct);
        }

        private void OnZoneRequested(ZoneId zone) => _zones.SwitchTo(zone);

        private void OnZoneChanged(ZoneId zone) => View.SetCurrent(zone);

        private void OnLockChanged(bool locked) => Refresh();

        private void OnStateChanged(GameState state) => Refresh();

        private void Refresh() => View.SetVisible(!_locks.IsLocked && _flow.State == GameState.Playing);
    }
}