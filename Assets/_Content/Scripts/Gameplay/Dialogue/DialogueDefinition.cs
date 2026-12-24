using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Dialogue
{
    [CreateAssetMenu(fileName = "Dialogue", menuName = "HandMade/Dialogue")]
    public sealed class DialogueDefinition : ScriptableObject
    {
        [SerializeField] private List<DialogueNode> _nodes = new();

        public DialogueNode First => _nodes.Count == 0 ? null : _nodes[0];

        public DialogueNode Find(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            foreach (var node in _nodes)
            {
                if (node.Id == id)
                    return node;
            }

            return null;
        }
    }
}