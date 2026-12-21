using System.Threading;
using Core.Scenes.SceneTranslation;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.Popups.EndGame
{
    public sealed class EndGamePresenter : PresenterBase<IEndGameView>, IPopupPresenter
    {
        public const string WindowId = "EndGamePopup";
        private const string MainMenuSceneId = "main_menu_scene";

        private readonly ISceneTransitionService _sceneTransitionService;

        public EndGamePresenter(ISceneTransitionService sceneTransitionService)
            => _sceneTransitionService = sceneTransitionService;

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.ExitClicked += OnExit;
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.ExitClicked -= OnExit;
            return base.HideAsync(ct);
        }

        private void OnExit() => _sceneTransitionService.TransitionToAsync(MainMenuSceneId).Forget();
    }
}