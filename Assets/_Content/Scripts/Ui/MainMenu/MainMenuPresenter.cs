using System.Threading;
using _Content.Scripts.Gameplay.Save;
using _Content.Scripts.Ui.Popups.Authors;
using _Content.Scripts.Ui.Settings;
using Core.Scenes.SceneTranslation;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;
using VContainer;

namespace _Content.Scripts.Ui.MainMenu
{
    public sealed class MainMenuPresenter : PresenterBase<IMainMenuView>
    {
        public const string WindowId = "MainMenu";
        private const string GameSceneId = "game_scene";

        private readonly ISceneTransitionService _sceneTransitionService;
        private readonly IUIService _uiService;
        private readonly ISaveService _saveService;
        private readonly IObjectResolver _resolver;

        public MainMenuPresenter(
            ISceneTransitionService sceneTransitionService,
            IUIService uiService,
            IObjectResolver resolver,
            ISaveService saveService)
        {
            _sceneTransitionService = sceneTransitionService;
            _uiService = uiService;
            _resolver = resolver;
            _saveService = saveService;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.NewGameClicked += OnNewGame;
            View.LoadGameClicked += OnLoadGame;
            View.SettingsClicked += OnSettings;
            View.AuthorClicked += OnAuthor;
            View.SetContinueVisible(_saveService.Exists);
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.NewGameClicked -= OnNewGame;
            View.LoadGameClicked -= OnLoadGame;
            View.SettingsClicked -= OnSettings;
            View.AuthorClicked -= OnAuthor;
            return base.HideAsync(ct);
        }

        private void OnNewGame() => _sceneTransitionService.TransitionToAsync(GameSceneId).Forget();
        private void OnAuthor() => _uiService.ShowPopupAsync(AuthorsPresenter.WindowId, _resolver).Forget();
        private void OnSettings() => _uiService.ShowPopupAsync(SettingsPresenter.WindowId, _resolver).Forget();
        
        private void OnLoadGame()
        {
            var data = _saveService.Load();

            if (data == null)
            {
                View.SetContinueVisible(false);
                _sceneTransitionService.TransitionToAsync(GameSceneId).Forget();
                return;
            }

            var sceneId = string.IsNullOrEmpty(data.SceneId) ? GameSceneId : data.SceneId;
            _sceneTransitionService.TransitionToAsync(sceneId, data).Forget();
        }
    }
}