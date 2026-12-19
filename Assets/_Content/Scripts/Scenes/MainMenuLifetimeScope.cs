using _Content.Scripts.Ui.MainMenu;
using Core.Ui;
using VContainer;
using VContainer.Unity;

public class MainMenuLifetimeScope : SceneLifetimeScope
{
    private const string MainMenuWindowKey = "Ui/windows/MainMenu";

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterWindow<MainMenuPresenter, MainMenuView>(MainMenuPresenter.WindowId, MainMenuWindowKey);
    }
}
