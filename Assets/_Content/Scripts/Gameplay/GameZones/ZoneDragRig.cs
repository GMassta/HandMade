using DG.Tweening;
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
        [SerializeField] private Transform _overviewTarget;
        [SerializeField] private float _overviewRadius = 9f;
        [SerializeField] private float _overviewYaw;
        [SerializeField] private float _overviewPitch = 35f;
        [SerializeField] private Vector2 _overviewPitchRange = new(5f, 75f);
        [SerializeField] private float _modeTransitionDuration = 0.45f;
        [SerializeField] private Vector2 _zoomRange = new(1.5f, 6f);
        [SerializeField] private float _zoomSensitivity = 0.5f;

        private float _yaw;
        private float _pitch;
        private float _blend;
        private float _inspectRadius;
        
        private WorkbenchCameraMode _mode;
        private Tween _transition;
        private bool _transitioning;

        private void Awake() => ResetToDefault();
        
        private void Update() => ApplyPose();

        public void ApplyDelta(Vector2 delta)
        {
            if (_transitioning)
                return;

            var range = _mode == WorkbenchCameraMode.Inspect ? _pitchRange : _overviewPitchRange;

            _yaw += delta.x * (_invertX ? -1f : 1f) * _sensitivity;
            _pitch -= delta.y * (_invertY ? -1f : 1f) * _sensitivity;

            _yaw = Mathf.Repeat(_yaw + 180f, 360f) - 180f;
            _pitch = Mathf.Clamp(_pitch, range.x, range.y);

            ApplyPose();
        }
        
        private void ApplyPose()
        {
            var overview = _overviewTarget == null ? _target : _overviewTarget;
            var inspect = _target == null ? _overviewTarget : _target;
            if (overview == null || inspect == null)
                return;

            var target = Vector3.Lerp(overview.position, inspect.position, _blend);
            var radius = Mathf.Lerp(_overviewRadius, _inspectRadius, _blend);
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);

            transform.position = target + rotation * new Vector3(0f, 0f, -radius);
            var toTarget = target - transform.position;
            if (toTarget.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(toTarget);
        }
        
        public void ApplyZoom(float delta)
        {
            if (_transitioning || _mode != WorkbenchCameraMode.Inspect || delta == 0f)
                return;

            _inspectRadius = Mathf.Clamp(_inspectRadius - delta * _zoomSensitivity, _zoomRange.x, _zoomRange.y);
            ApplyPose();
        }

        public void ResetToDefault()
        {
            _transition?.Kill();
            _transitioning = false;
            _blend = _mode == WorkbenchCameraMode.Inspect ? 1f : 0f;
            _inspectRadius = Mathf.Clamp(_radius, _zoomRange.x, _zoomRange.y);
            _yaw = _mode == WorkbenchCameraMode.Inspect ? _defaultYaw : _overviewYaw;
            _pitch = _mode == WorkbenchCameraMode.Inspect ? _defaultPitch : _overviewPitch;
            ApplyPose();
        }
        
        public void SetMode(WorkbenchCameraMode mode, bool instant)
        {
            _mode = mode;
            _transition?.Kill();

            var toBlend = mode == WorkbenchCameraMode.Inspect ? 1f : 0f;
            var toYaw = mode == WorkbenchCameraMode.Inspect ? _defaultYaw : _overviewYaw;
            var toPitch = mode == WorkbenchCameraMode.Inspect ? _defaultPitch : _overviewPitch;

            if (instant || _modeTransitionDuration <= 0f)
            {
                _blend = toBlend;
                _yaw = toYaw;
                _pitch = toPitch;
                _transitioning = false;
                ApplyPose();
                return;
            }

            var fromBlend = _blend;
            var fromYaw = _yaw;
            var fromPitch = _pitch;
            var progress = 0f;

            _transitioning = true;
            _transition = DOTween.To(() => progress, value => progress = value, 1f, _modeTransitionDuration)
                .SetEase(Ease.InOutCubic)
                .OnUpdate(() =>
                {
                    _blend = Mathf.Lerp(fromBlend, toBlend, progress);
                    _yaw = Mathf.LerpAngle(fromYaw, toYaw, progress);
                    _pitch = Mathf.Lerp(fromPitch, toPitch, progress);
                })
                .OnComplete(() => _transitioning = false)
                .SetLink(gameObject);
        }

        private void OnDestroy() => _transition?.Kill();
    }
}