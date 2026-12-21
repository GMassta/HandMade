using _Content.Scripts.Gameplay.Settings;
using _Content.Scripts.Ui.MainMenu;
using _Content.Scripts.Ui.Popups.Authors;
using _Content.Scripts.Ui.Settings;
using Core.Ui;
using VContainer;
using VContainer.Unity;

public class MainMenuLifetimeScope : SceneLifetimeScope
{
    private const string MainMenuWindowKey = "Ui/windows/MainMenu";
    private const string AuthorsPopupKey = "Ui/popups/AuthorsPopup";
    private const string SettingsPopupKey = "Ui/popups/SettingsPopup";

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterPopup<SettingsPresenter, SettingsView>(SettingsPresenter.WindowId, SettingsPopupKey);
        builder.RegisterWindow<MainMenuPresenter, MainMenuView>(MainMenuPresenter.WindowId, MainMenuWindowKey);
        builder.RegisterPopup<AuthorsPresenter, AuthorsView>(AuthorsPresenter.WindowId, AuthorsPopupKey);
        
        builder.RegisterEntryPoint<SceneSettingsInitializer>();
    }
}
