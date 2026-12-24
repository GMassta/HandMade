using System.Threading;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.Game
{
    public sealed class GameWindowPresenter : PresenterBase<IGameWindowView>
    {
        public const string WindowId = "GameWindow";
        
        private readonly IZoneCameraService _zones;

        public GameWindowPresenter(IZoneCameraService zones)
        {
            _zones = zones;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.ZoneRequested += _zones.SwitchTo;
            _zones.ZoneChanged += View.SetActiveZone;
            View.SetActiveZone(_zones.CurrentZone);
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.ZoneRequested -= _zones.SwitchTo;
            _zones.ZoneChanged -= View.SetActiveZone;
            return base.HideAsync(ct);
        }
    }
}