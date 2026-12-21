using System;
using System.Threading;
using _Content.Scripts.Ui.Settings;
using Core.Scenes.SceneTranslation;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;
using VContainer;

namespace _Content.Scripts.Ui.Popups.Pause
{
    public sealed class PauseMenuPresenter : PresenterBase<IPauseMenuView>, IPauseMenuPresenter
    {
        public const string WindowId = "PauseMenu";
        private const string MainMenuSceneId = "main_menu_scene";

        private readonly ISceneTransitionService _sceneTransitionService;
        private readonly IUIService _uiService;
        private readonly IObjectResolver _resolver;

        public event Action ResumeRequested;

        public PauseMenuPresenter(
            ISceneTransitionService sceneTransitionService,
            IUIService uiService,
            IObjectResolver resolver)
        {
            _sceneTransitionService = sceneTransitionService;
            _uiService = uiService;
            _resolver = resolver;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.ResumeClicked += OnResume;
            View.SettingsClicked += OnSettings;
            View.QuitClicked += OnQuit;
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.ResumeClicked -= OnResume;
            View.SettingsClicked -= OnSettings;
            View.QuitClicked -= OnQuit;
            return base.HideAsync(ct);
        }

        private void OnResume() => ResumeRequested?.Invoke();
        private void OnSettings() => _uiService.ShowPopupAsync(SettingsPresenter.WindowId, _resolver).Forget();
        private void OnQuit() => _sceneTransitionService.TransitionToAsync(MainMenuSceneId).Forget();
    }
}