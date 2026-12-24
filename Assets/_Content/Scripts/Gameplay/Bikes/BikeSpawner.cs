using System;
using _Content.Scripts.Gameplay.Orders;
using UnityEngine;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeSpawner : IStartable, IDisposable
    {
        private readonly IOrderService _orders;
        private readonly IBikeRegistry _registry;
        private readonly IBikePlacementService _placement;
        private readonly BikeZoneRig _rig;

        public BikeSpawner(IOrderService orders, IBikeRegistry registry, BikeZoneRig rig, IBikePlacementService placement)
        {
            _orders = orders;
            _registry = registry;
            _rig = rig;
            _placement = placement;
        }

        public void Start() => _orders.Issued += OnIssued;

        public void Dispose() => _orders.Issued -= OnIssued;

        private void OnIssued(OrderDefinition order)
        {
            var zone = _rig.IssueZone;
            if (_rig.Prefab == null || zone == null)
                return;

            var pose = _placement.GetSpawnPose(zone);
            var bike = UnityEngine.Object.Instantiate(_rig.Prefab, pose.position, pose.rotation);
            bike.Initialize(order, zone);
            _registry.Add(bike);
        }
    }
}