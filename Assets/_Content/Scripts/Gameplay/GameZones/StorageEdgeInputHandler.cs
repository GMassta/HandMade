using System;
using _Content.Scripts.Gameplay.Flow;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class StorageEdgeInputHandler : IStartable, ITickable, IDisposable
    {
        private readonly StoragePoseRig _rig;
        private readonly IZoneCameraService _zones;
        private readonly IGameFlowService _flow;
        private readonly IUiPointerFilter _pointer;
        private int _direction;
        private float _timer;

        public StorageEdgeInputHandler(StoragePoseRig rig, IZoneCameraService zones, IGameFlowService flow, IUiPointerFilter pointer)
        {
            _rig = rig;
            _zones = zones;
            _flow = flow;
            _pointer = pointer;
        }

        public void Start() => _zones.ZoneChanged += OnZoneChanged;

        public void Dispose() => _zones.ZoneChanged -= OnZoneChanged;

        public void Tick()
        {
            var mouse = Mouse.current;
            if (_zones.CurrentZone != ZoneId.Storage || _flow.State != GameState.Playing || mouse == null || _pointer.IsOverUi())
            {
                Clear();
                return;
            }

            var settings = _rig.Edge;
            var direction = ResolveDirection(Mathf.Clamp01(mouse.position.ReadValue().x / Screen.width), settings);
            if (direction == 0)
            {
                Clear();
                return;
            }

            if (direction != _direction)
            {
                _direction = direction;
                _timer = settings.RepeatDelay;
                _rig.Move(direction);
                return;
            }

            if (settings.RepeatDelay <= 0f)
                return;

            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            _timer = settings.RepeatDelay;
            _rig.Move(direction);
        }

        private void OnZoneChanged(ZoneId zone)
        {
            Clear();
            if (zone == ZoneId.Storage)
                _rig.ResetToDefault();
        }

        private void Clear()
        {
            _direction = 0;
            _timer = 0f;
        }

        private int ResolveDirection(float x, StorageEdgeSettings settings)
        {
            var band = Mathf.Clamp(settings.BandWidth, 0.01f, 0.45f);
            var exit = Mathf.Clamp(band + settings.Hysteresis, band, 0.49f);

            if (x <= (_direction < 0 ? exit : band))
                return -1;

            if (x >= 1f - (_direction > 0 ? exit : band))
                return 1;

            return 0;
        }
    }
}