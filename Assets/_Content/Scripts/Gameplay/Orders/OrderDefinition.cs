using UnityEngine;

namespace _Content.Scripts.Gameplay.Orders
{
    [CreateAssetMenu(fileName = "Order", menuName = "HandMade/Order")]
    public sealed class OrderDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;

        public string Id => _id;
        public string Title => _title;
    }
}