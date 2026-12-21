using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.Save;
using _Content.Scripts.Gameplay.Settings;
using _Content.Scripts.Ui.Game;
using _Content.Scripts.Ui.Popups.EndGame;
using _Content.Scripts.Ui.Popups.Pause;
using _Content.Scripts.Ui.Settings;
using Core.Ui;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Scenes
{
    public class GameSceneLifetimeScope : SceneLifetimeScope
    {
        private const string GameWindowKey = "Ui/windows/GameWindow";
        private const string PauseMenuKey = "Ui/popups/PauseMenu";
        private const string EndGamePopupKey = "Ui/popups/GameEndPopup";
        private const string SettingsPopupKey = "Ui/popups/SettingsPopup";

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterWindow<GameWindowPresenter, GameWindowView>(GameWindowPresenter.WindowId, GameWindowKey);
            builder.RegisterPopup<SettingsPresenter, SettingsView>(SettingsPresenter.WindowId, SettingsPopupKey);
            builder.RegisterPopup<PauseMenuPresenter, PauseMenuView>(PauseMenuPresenter.WindowId, PauseMenuKey);
            builder.RegisterPopup<EndGamePresenter, EndGameView>(EndGamePresenter.WindowId, EndGamePopupKey);
            
            builder.Register<GameSaveOnExit>(Lifetime.Scoped);
            builder.RegisterBuildCallback(resolver => resolver.Resolve<GameSaveOnExit>());

            builder.Register<GameFlowService>(Lifetime.Scoped).As<IGameFlowService>();

            builder.RegisterEntryPoint<PauseController>();
            builder.RegisterEntryPoint<GameplayInputGate>();
            builder.RegisterEntryPoint<EndGameController>();
            builder.RegisterEntryPoint<GameOverTestTrigger>();
            builder.RegisterEntryPoint<SceneSettingsInitializer>();
        }
    }
}