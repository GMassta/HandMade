using System;
using System.Collections.Generic;
using _Content.Scripts.Gameplay.Dialogue;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Dialogue
{
    public sealed class DialogueView : ViewBase, IDialogueView
    {
        private Label _speaker;
        private Label _text;
        private VisualElement _options;
        private Button _continue;

        public event Action<int> OptionSelected;
        public event Action Continued;

        public void SetSpeaker(string speaker) => _speaker.text = speaker;

        public void SetText(string text) => _text.text = text;

        public void SetOptions(IReadOnlyList<DialogueOption> options)
        {
            _options.Clear();

            for (var i = 0; i < options.Count; i++)
            {
                var index = i;
                var button = new Button(() => OptionSelected?.Invoke(index)) { text = options[i].Text };
                _options.Add(button);
            }

            _continue.style.display = options.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        protected override void OnVisualAttached()
        {
            _speaker = Root.Q<Label>("speaker-label");
            _text = Root.Q<Label>("text-label");
            _options = Root.Q<VisualElement>("options-container");
            _continue = Root.Q<Button>("continue-button");
            _continue.clicked += () => Continued?.Invoke();
        }
    }
}