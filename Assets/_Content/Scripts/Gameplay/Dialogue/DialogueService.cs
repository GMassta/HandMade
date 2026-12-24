using System;
using System.Collections.Generic;
using _Content.Scripts.Gameplay.Visitors;

namespace _Content.Scripts.Gameplay.Dialogue
{
    public sealed class DialogueService : IDialogueService
    {
        private static readonly IReadOnlyList<DialogueOption> NoOptions = Array.Empty<DialogueOption>();

        private DialogueDefinition _dialogue;
        private DialogueNode _node;

        public bool IsOpen => _node != null;
        public string SpeakerName { get; private set; }
        public string Text => _node?.Text;
        public IReadOnlyList<DialogueOption> Options => _node?.Options ?? NoOptions;

        public event Action Opened;
        public event Action Changed;
        public event Action Closed;
        public event Action<DialogueEffect> EffectRequested;

        public void Open(CharacterDefinition character, DialogueDefinition dialogue)
        {
            if (IsOpen || character == null || dialogue == null)
                return;

            _node = dialogue.First;
            if (_node == null)
                return;

            _dialogue = dialogue;
            SpeakerName = character.DisplayName;
            Opened?.Invoke();
        }

        public void Continue()
        {
            if (!IsOpen || _node.Options.Count > 0)
                return;

            Advance(_node.NextId);
        }

        public void Select(int index)
        {
            if (!IsOpen || index < 0 || index >= _node.Options.Count)
                return;

            Advance(_node.Options[index].NextId);
        }

        public void Close()
        {
            if (!IsOpen)
                return;

            _node = null;
            _dialogue = null;
            SpeakerName = null;
            Closed?.Invoke();
        }

        private void Advance(string nextId)
        {
            var effect = _node.Effect;
            var next = _dialogue.Find(nextId);

            if (effect != DialogueEffect.None)
                EffectRequested?.Invoke(effect);

            if (!IsOpen)
                return;

            if (next == null)
            {
                Close();
                return;
            }

            _node = next;
            Changed?.Invoke();
        }
    }
}