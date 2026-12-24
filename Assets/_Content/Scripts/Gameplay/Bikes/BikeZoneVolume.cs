using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeZoneVolume : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private int _priority;
        [SerializeField] private float _spacing = 0.9f;
        
        [SerializeField] private Vector3 _size = new(2f, 2f, 2f);
        [SerializeField] private int _capacity = 1;
        [SerializeField] private bool _fixed;
        [SerializeField] private Transform _fixedPoint;
        [SerializeField] private MeshRenderer _highlight;

        public string Id => _id;
        public int Priority => _priority;
        public float Spacing => _spacing;
        public int Capacity => _capacity;
        public MeshRenderer Highlight => _highlight;
        public Bounds Bounds => new(transform.position, _size);

        public bool Contains(Vector3 point)
        {
            var bounds = Bounds;
            return point.x >= bounds.min.x && point.x <= bounds.max.x &&
                   point.z >= bounds.min.z && point.z <= bounds.max.z;
        }

        public Vector3 Clamp(Vector3 point, float height)
        {
            var bounds = Bounds;
            return new Vector3(
                Mathf.Clamp(point.x, bounds.min.x, bounds.max.x),
                height,
                Mathf.Clamp(point.z, bounds.min.z, bounds.max.z));
        }
        
        public bool TryGetFixedPose(float height, out Vector3 position, out Quaternion rotation)
        {
            position = default;
            rotation = default;

            if (!_fixed)
                return false;

            if (_fixedPoint != null)
            {
                position = _fixedPoint.position;
                rotation = _fixedPoint.rotation;
                return true;
            }

            var center = Bounds.center;
            position = new Vector3(center.x, height, center.z);
            rotation = Quaternion.identity;
            return true;
        }
    }
}