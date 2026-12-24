using System;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.ZoneNavigation
{
    public sealed class ZoneNavigationView : ViewBase, IZoneNavigationView
    {
        private Button _entrance;
        private Button _workbench;
        private Button _storage;

        public event Action<ZoneId> ZoneRequested;

        public void SetVisible(bool visible) =>
            Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        public void SetCurrent(ZoneId zone)
        {
            Apply(_entrance, zone == ZoneId.Entrance);
            Apply(_workbench, zone == ZoneId.Workbench);
            Apply(_storage, zone == ZoneId.Storage);
        }

        protected override void OnVisualAttached()
        {
            _entrance = Root.Q<Button>("zone-entrance");
            _workbench = Root.Q<Button>("zone-workbench");
            _storage = Root.Q<Button>("zone-storage");

            _entrance.clicked += () => ZoneRequested?.Invoke(ZoneId.Entrance);
            _workbench.clicked += () => ZoneRequested?.Invoke(ZoneId.Workbench);
            _storage.clicked += () => ZoneRequested?.Invoke(ZoneId.Storage);
        }

        private static void Apply(Button button, bool active) =>
            button.EnableInClassList("zone-button-active", active);
    }
}