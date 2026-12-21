using System;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.MainMenu
{
    public sealed class MainMenuView : ViewBase, IMainMenuView
    {
        private Button _loadGame;
        
        public event Action NewGameClicked;
        public event Action LoadGameClicked;
        public event Action SettingsClicked;
        public event Action AuthorClicked;
        
        
        public void SetContinueVisible(bool visible)
            => _loadGame.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        protected override void OnVisualAttached()
        {
            _loadGame = Root.Q<Button>("btn-load-game");
            _loadGame.clicked += () => LoadGameClicked?.Invoke();
            Root.Q<Button>("btn-new-game").clicked += () => NewGameClicked?.Invoke();
            Root.Q<Button>("btn-settings").clicked += () => SettingsClicked?.Invoke();
            Root.Q<Button>("btn-author").clicked += () => AuthorClicked?.Invoke();
        }
    }
}