using System.Threading;
using Core.Scenes.SceneTranslation;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.MainMenu
{
    public sealed class MainMenuPresenter : PresenterBase<IMainMenuView>
    {
        public const string WindowId = "MainMenu";
        private const string GameSceneId = "game_scene";

        private readonly ISceneTransitionService _sceneTransitionService;

        public MainMenuPresenter(ISceneTransitionService sceneTransitionService)
            => _sceneTransitionService = sceneTransitionService;

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.NewGameClicked += OnNewGame;
            View.LoadGameClicked += OnLoadGame;
            View.SettingsClicked += OnSettings;
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.NewGameClicked -= OnNewGame;
            View.LoadGameClicked -= OnLoadGame;
            View.SettingsClicked -= OnSettings;
            return base.HideAsync(ct);
        }

        private void OnNewGame() => _sceneTransitionService.TransitionToAsync(GameSceneId).Forget();
        private void OnLoadGame() => _sceneTransitionService.TransitionToAsync(GameSceneId).Forget();
        private void OnSettings() => CoreLog.Log("Settings: попап настроек ещё не реализован");
    }
}