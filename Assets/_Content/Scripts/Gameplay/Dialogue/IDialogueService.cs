using System;
using System.Collections.Generic;
using _Content.Scripts.Gameplay.Visitors;

namespace _Content.Scripts.Gameplay.Dialogue
{
    public interface IDialogueService
    {
        bool IsOpen { get; }
        string SpeakerName { get; }
        string Text { get; }
        IReadOnlyList<DialogueOption> Options { get; }
        event Action Opened;
        event Action Changed;
        event Action Closed;
        event Action<DialogueEffect> EffectRequested;
        void Open(CharacterDefinition character, DialogueDefinition dialogue);
        void Continue();
        void Select(int index);
        void Close();
    }
}