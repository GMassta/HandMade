using System;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class ZoneInputHandler : IStartable, IDisposable
    {
        private readonly IZoneCameraService _zones;
        private readonly GameController _input;

        public ZoneInputHandler(IZoneCameraService zones, GameController input)
        {
            _zones = zones;
            _input = input;
        }

        public void Start()
        {
            _input.Controll.Zone1.performed += OnZone1;
            _input.Controll.Zone2.performed += OnZone2;
            _input.Controll.Zone3.performed += OnZone3;
        }

        public void Dispose()
        {
            _input.Controll.Zone1.performed -= OnZone1;
            _input.Controll.Zone2.performed -= OnZone2;
            _input.Controll.Zone3.performed -= OnZone3;
        }

        private void OnZone1(InputAction.CallbackContext context) => _zones.SwitchTo(ZoneId.Entrance);
        private void OnZone2(InputAction.CallbackContext context) => _zones.SwitchTo(ZoneId.Workbench);
        private void OnZone3(InputAction.CallbackContext context) => _zones.SwitchTo(ZoneId.Storage);
    }
}