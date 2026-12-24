using System;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Game
{
    public sealed class GameWindowView : ViewBase, IGameWindowView
    {
        public event Action<ZoneId> ZoneRequested;
        
        private Button _entranceButton;
        private Button _workbenchButton;
        private Button _storageButton;
        
        protected override void OnVisualAttached()
        {
            _workbenchButton = Root.Q<Button>("ZoneWorkbench");
            _entranceButton = Root.Q<Button>("ZoneEntrance");
            _storageButton = Root.Q<Button>("ZoneStorage");

            _entranceButton.clicked += () => ZoneRequested?.Invoke(ZoneId.Entrance);
            _workbenchButton.clicked += () => ZoneRequested?.Invoke(ZoneId.Workbench);
            _storageButton.clicked += () => ZoneRequested?.Invoke(ZoneId.Storage);
        }

        public void SetActiveZone(ZoneId zone)
        {
            _entranceButton.EnableInClassList("zone-button-active", zone == ZoneId.Entrance);
            _workbenchButton.EnableInClassList("zone-button-active", zone == ZoneId.Workbench);
            _storageButton.EnableInClassList("zone-button-active", zone == ZoneId.Storage);
        }
    }
}