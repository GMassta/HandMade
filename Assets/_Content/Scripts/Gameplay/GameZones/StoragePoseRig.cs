using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class StoragePoseRig : MonoBehaviour
    {
        [SerializeField] private List<StorageCameraPose> _poses = new();
        [SerializeField] private int _defaultIndex;
        [SerializeField] private float _transitionDuration = 0.35f;
        [SerializeField] private StorageEdgeSettings _edge = new();

        private Vector3 _basePosition;
        private int _index;
        private float _yaw;
        private float _pitch;
        private Vector3 _offset;
        private float _fromYaw;
        private float _fromPitch;
        private Vector3 _fromOffset;
        private float _elapsed;
        private bool _moving;

        public StorageEdgeSettings Edge => _edge;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            ResetToDefault();
        }

        public void Move(int direction)
        {
            if (_poses.Count == 0 || direction == 0)
                return;

            var next = Mathf.Clamp(_index + direction, 0, _poses.Count - 1);
            if (next == _index)
                return;

            _index = next;
            _fromYaw = _yaw;
            _fromPitch = _pitch;
            _fromOffset = _offset;
            _elapsed = 0f;
            _moving = true;
        }

        public void ResetToDefault()
        {
            if (_poses.Count == 0)
                return;

            _index = Mathf.Clamp(_defaultIndex, 0, _poses.Count - 1);
            var pose = _poses[_index];
            _yaw = pose.Yaw;
            _pitch = pose.Pitch;
            _offset = pose.Offset;
            _moving = false;
            ApplyPose();
        }

        private void Update()
        {
            if (!_moving)
                return;

            var pose = _poses[_index];
            _elapsed += Time.deltaTime;
            var t = _transitionDuration <= 0f ? 1f : Mathf.Clamp01(_elapsed / _transitionDuration);
            var eased = Mathf.SmoothStep(0f, 1f, t);

            _yaw = Mathf.LerpAngle(_fromYaw, pose.Yaw, eased);
            _pitch = Mathf.LerpAngle(_fromPitch, pose.Pitch, eased);
            _offset = Vector3.Lerp(_fromOffset, pose.Offset, eased);

            if (t >= 1f)
                _moving = false;

            ApplyPose();
        }

        private void ApplyPose()
        {
            transform.localPosition = _basePosition + _offset;
            transform.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }
}