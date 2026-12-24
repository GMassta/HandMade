using System;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Dialogue
{
    [Serializable]
    public sealed class DialogueOption
    {
        [SerializeField] private string _text;
        [SerializeField] private string _nextId;

        public string Text => _text;
        public string NextId => _nextId;
    }
}