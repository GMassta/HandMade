using System;
using Core.Ui;

namespace _Content.Scripts.Ui.Popups.Pause
{
    public interface IPauseMenuView : IView
    {
        event Action ResumeClicked;
        event Action SettingsClicked;
        event Action QuitClicked;
    }
}