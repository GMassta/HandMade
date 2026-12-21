using System;
using Core.Ui;

namespace _Content.Scripts.Ui.Popups.EndGame
{
    public interface IEndGameView : IView
    {
        event Action ExitClicked;
    }
}