using System;
using System.Collections.Generic;
using _Content.Scripts.Gameplay.Dialogue;
using Core.Ui;

namespace _Content.Scripts.Ui.Dialogue
{
    public interface IDialogueView : IView
    {
        event Action<int> OptionSelected;
        event Action Continued;
        void SetSpeaker(string speaker);
        void SetText(string text);
        void SetOptions(IReadOnlyList<DialogueOption> options);
    }
}