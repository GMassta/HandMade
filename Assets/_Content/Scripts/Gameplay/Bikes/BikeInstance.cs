using _Content.Scripts.Gameplay.Orders;
using DG.Tweening;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeInstance : MonoBehaviour
    {
        [SerializeField] private float _moveDuration = 0.2f;

        private Tween _move;

        public OrderDefinition Order { get; private set; }
        public BikeZoneVolume Zone { get; private set; }

        public void Initialize(OrderDefinition order, BikeZoneVolume zone)
        {
            Order = order;
            Zone = zone;
        }

        public void Place(BikeZoneVolume zone, Vector3 position, Quaternion? rotation = null)
        {
            Zone = zone;
            _move?.Kill();

            var sequence = DOTween.Sequence();
            sequence.Append(transform.DOMove(position, _moveDuration).SetEase(Ease.OutCubic));

            if (rotation.HasValue)
                sequence.Join(transform.DORotateQuaternion(rotation.Value, _moveDuration).SetEase(Ease.OutCubic));

            _move = sequence.SetLink(gameObject);
        }

        private void OnDestroy() => _move?.Kill();
    }
}