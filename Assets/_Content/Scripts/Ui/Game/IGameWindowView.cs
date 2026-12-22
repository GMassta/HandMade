using System;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;

namespace _Content.Scripts.Ui.Game
{
    public interface IGameWindowView : IView
    {
        event Action<ZoneId> ZoneRequested;
        void SetActiveZone(ZoneId zone);
    }
}