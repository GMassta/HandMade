using System.Collections.Generic;
using _Content.Scripts.Gameplay.Orders;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Visitors
{
    public sealed class CharacterSelector : ICharacterSelector
    {
        private readonly IOrderService _orders;
        private readonly List<CharacterDefinition> _eligible = new();

        public CharacterSelector(IOrderService orders) => _orders = orders;

        public bool IsEligible(CharacterDefinition character, CharacterPoolDefinition pool)
        {
            if (character == null || pool == null)
                return false;

            return character.Order == null || !pool.BlockEmployersWhileOrderActive || !_orders.HasActiveOrder;
        }

        public CharacterDefinition Pick(CharacterPoolDefinition pool)
        {
            if (pool == null)
                return null;

            _eligible.Clear();
            foreach (var character in pool.Characters)
            {
                if (IsEligible(character, pool))
                    _eligible.Add(character);
            }

            return _eligible.Count == 0 ? null : _eligible[Random.Range(0, _eligible.Count)];
        }
    }
}