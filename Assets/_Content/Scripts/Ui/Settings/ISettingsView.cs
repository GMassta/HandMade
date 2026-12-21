using System;
using _Content.Scripts.Gameplay.Settings;
using Core.Ui;

namespace _Content.Scripts.Ui.Settings
{
    public interface ISettingsView : IView
    {
        event Action<GameSettings> Changed;
        event Action AcceptClicked;
        event Action CancelClicked;
        void SetValues(GameSettings settings);
        void SetDirty(bool dirty);
    }
}