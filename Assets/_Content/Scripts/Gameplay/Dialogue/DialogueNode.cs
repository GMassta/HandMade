using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Dialogue
{
    [Serializable]
    public sealed class DialogueNode
    {
        [SerializeField] private string _id;
        [SerializeField, TextArea] private string _text;
        [SerializeField] private DialogueEffect _effect;
        [SerializeField] private string _nextId;
        [SerializeField] private List<DialogueOption> _options = new();

        public string Id => _id;
        public string Text => _text;
        public DialogueEffect Effect => _effect;
        public string NextId => _nextId;
        public IReadOnlyList<DialogueOption> Options => _options;
    }
}