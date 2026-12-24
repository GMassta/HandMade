using System;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;

namespace _Content.Scripts.Ui.ZoneNavigation
{
    public interface IZoneNavigationView : IView
    {
        event Action<ZoneId> ZoneRequested;
        void SetVisible(bool visible);
        void SetCurrent(ZoneId zone);
    }
}