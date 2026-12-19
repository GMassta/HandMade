using System;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.MainMenu
{
    public sealed class MainMenuView : ViewBase, IMainMenuView
    {
        public event Action NewGameClicked;
        public event Action LoadGameClicked;
        public event Action SettingsClicked;

        protected override void OnVisualAttached()
        {
            Root.Q<Button>("btn-new-game").clicked += () => NewGameClicked?.Invoke();
            Root.Q<Button>("btn-load-game").clicked += () => LoadGameClicked?.Invoke();
            Root.Q<Button>("btn-settings").clicked += () => SettingsClicked?.Invoke();
        }
    }
}