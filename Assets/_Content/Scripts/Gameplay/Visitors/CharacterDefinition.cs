using _Content.Scripts.Gameplay.Dialogue;
using _Content.Scripts.Gameplay.Orders;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Visitors
{
    [CreateAssetMenu(fileName = "Character", menuName = "HandMade/Character")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private DialogueDefinition _dialogue;
        [SerializeField] private OrderDefinition _order;
        [SerializeField] private float _idleDuration = 2f;

        public string Id => _id;
        public string DisplayName => _displayName;
        public float IdleDuration => _idleDuration;
        
        public Sprite Sprite => _sprite;
        public OrderDefinition Order => _order;
        public DialogueDefinition Dialogue => _dialogue;
    }
}