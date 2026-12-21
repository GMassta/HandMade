using System;
using Core.Ui;

namespace _Content.Scripts.Ui.Popups.Pause
{
    public interface IPauseMenuPresenter : IPopupPresenter
    {
        event Action ResumeRequested;
    }
}