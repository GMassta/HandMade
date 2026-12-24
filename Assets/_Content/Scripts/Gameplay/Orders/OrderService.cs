using System;
using System.Collections.Generic;

namespace _Content.Scripts.Gameplay.Orders
{
    public sealed class OrderService : IOrderService
    {
        private readonly List<OrderDefinition> _orders = new();

        public IReadOnlyList<OrderDefinition> ActiveOrders => _orders;
        public bool HasActiveOrder => _orders.Count > 0;
        public event Action<OrderDefinition> Issued;
        public event Action<OrderDefinition> Completed;

        public bool Issue(OrderDefinition order)
        {
            if (order == null || _orders.Contains(order))
                return false;

            _orders.Add(order);
            Issued?.Invoke(order);
            return true;
        }

        public void Complete(OrderDefinition order)
        {
            if (order == null || !_orders.Remove(order))
                return;

            Completed?.Invoke(order);
        }
    }
}