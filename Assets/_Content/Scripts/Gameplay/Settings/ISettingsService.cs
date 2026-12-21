using System;

namespace _Content.Scripts.Gameplay.Settings
{
    public interface ISettingsService
    {
        GameSettings Current { get; }
        GameSettings Saved { get; }
        event Action<GameSettings> Changed;
        void Apply(GameSettings settings);
        void Commit();
        void Cancel();
    }
}