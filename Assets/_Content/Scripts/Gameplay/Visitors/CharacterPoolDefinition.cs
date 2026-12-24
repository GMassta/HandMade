using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Visitors
{
    [CreateAssetMenu(fileName = "CharacterPool", menuName = "HandMade/Character Pool")]
    public sealed class CharacterPoolDefinition : ScriptableObject
    {
        [SerializeField] private List<CharacterDefinition> _characters = new();
        [SerializeField] private float _nextDelay = 8f;
        [SerializeField] private bool _blockEmployersWhileOrderActive = true;

        public IReadOnlyList<CharacterDefinition> Characters => _characters;
        public float NextDelay => _nextDelay;
        public bool BlockEmployersWhileOrderActive => _blockEmployersWhileOrderActive;
    }
}