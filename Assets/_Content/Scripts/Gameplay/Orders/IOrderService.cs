using System;
using System.Collections.Generic;

namespace _Content.Scripts.Gameplay.Orders
{
    public interface IOrderService
    {
        IReadOnlyList<OrderDefinition> ActiveOrders { get; }
        bool HasActiveOrder { get; }
        event Action<OrderDefinition> Issued;
        event Action<OrderDefinition> Completed;
        bool Issue(OrderDefinition order);
        void Complete(OrderDefinition order);
    }
}