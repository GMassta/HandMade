using UnityEngine;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneDragRig : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _radius = 3f;
        [SerializeField] private float _defaultYaw;
        [SerializeField] private float _defaultPitch;
        [SerializeField] private Vector2 _pitchRange = new(-20f, 20f);
        [SerializeField] private float _sensitivity = 0.1f;
        [SerializeField] private bool _invertX;
        [SerializeField] private bool _invertY;

        private float _yaw;
        private float _pitch;

        private void Awake() => ResetToDefault();

        public void ApplyDelta(Vector2 delta)
        {
            _yaw += delta.x * (_invertX ? -1f : 1f) * _sensitivity;
            _pitch -= delta.y * (_invertY ? -1f : 1f) * _sensitivity;

            _yaw = Mathf.Repeat(_yaw + 180f, 360f) - 180f;
            _pitch = Mathf.Clamp(_pitch, _pitchRange.x, _pitchRange.y);

            ApplyPose();
        }

        public void ResetToDefault()
        {
            _yaw = _defaultYaw;
            _pitch = _defaultPitch;
            ApplyPose();
        }

        private void ApplyPose()
        {
            if (_target == null)
                return;

            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position = _target.position + rotation * new Vector3(0f, 0f, -_radius);
            var toTarget = _target.position - transform.position;
            if (toTarget.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(toTarget);
        }
    }
}