using System;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Popups.Pause
{
    public sealed class PauseMenuView : ViewBase, IPauseMenuView
    {
        public event Action ResumeClicked;
        public event Action SettingsClicked;
        public event Action QuitClicked;

        protected override void OnVisualAttached()
        {
            Root.Q<Button>("btn-resume").clicked += () => ResumeClicked?.Invoke();
            Root.Q<Button>("btn-settings").clicked += () => SettingsClicked?.Invoke();
            Root.Q<Button>("btn-quit").clicked += () => QuitClicked?.Invoke();
        }
    }
}