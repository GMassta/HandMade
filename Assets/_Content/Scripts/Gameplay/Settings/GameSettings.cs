using UnityEngine;

namespace _Content.Scripts.Gameplay.Settings
{
    public enum AntiAliasingMode
    {
        Off = 1,
        X2 = 2,
        X4 = 4,
        X8 = 8
    }

    public sealed class GameSettings
    {
        public float MusicVolume { get; set; } = 0.8f;
        public float SfxVolume { get; set; } = 0.8f;
        public AntiAliasingMode AntiAliasing { get; set; } = AntiAliasingMode.X4;
        public bool PostEffects { get; set; } = true;

        public GameSettings Clone() => new()
        {
            MusicVolume = MusicVolume,
            SfxVolume = SfxVolume,
            AntiAliasing = AntiAliasing,
            PostEffects = PostEffects
        };

        public bool SameAs(GameSettings other)
            => other != null
               && Mathf.Approximately(MusicVolume, other.MusicVolume)
               && Mathf.Approximately(SfxVolume, other.SfxVolume)
               && AntiAliasing == other.AntiAliasing
               && PostEffects == other.PostEffects;
    }
}