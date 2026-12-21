using System;
using Core.Ui;

namespace _Content.Scripts.Ui.MainMenu
{
    public interface IMainMenuView : IView
    {
        event Action NewGameClicked;
        event Action LoadGameClicked;
        event Action SettingsClicked;
        event Action AuthorClicked;
        void SetContinueVisible(bool visible);
    }
}