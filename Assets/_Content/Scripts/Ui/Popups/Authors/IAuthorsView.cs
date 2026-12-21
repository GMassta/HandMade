using System;
using Core.Ui;

namespace _Content.Scripts.Ui.Popups.Authors
{
    public interface IAuthorsView : IView
    {
        event Action BackClicked;
    }
}