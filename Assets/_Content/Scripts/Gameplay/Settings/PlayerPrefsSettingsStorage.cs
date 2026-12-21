using UnityEngine;

namespace _Content.Scripts.Gameplay.Settings
{
    public sealed class PlayerPrefsSettingsStorage : ISettingsStorage
    {
        private const string MusicKey = "settings.music_volume";
        private const string SfxKey = "settings.sfx_volume";
        private const string AntiAliasingKey = "settings.anti_aliasing";
        private const string PostEffectsKey = "settings.post_effects";

        public GameSettings Load()
        {
            var defaults = new GameSettings();
            var antiAliasing = (AntiAliasingMode)PlayerPrefs.GetInt(AntiAliasingKey, (int)defaults.AntiAliasing);

            if (antiAliasing != AntiAliasingMode.Off
                && antiAliasing != AntiAliasingMode.X2
                && antiAliasing != AntiAliasingMode.X4
                && antiAliasing != AntiAliasingMode.X8)
                antiAliasing = defaults.AntiAliasing;

            return new GameSettings
            {
                MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, defaults.MusicVolume)),
                SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, defaults.SfxVolume)),
                AntiAliasing = antiAliasing,
                PostEffects = PlayerPrefs.GetInt(PostEffectsKey, defaults.PostEffects ? 1 : 0) == 1
            };
        }

        public void Save(GameSettings settings)
        {
            PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(settings.MusicVolume));
            PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(settings.SfxVolume));
            PlayerPrefs.SetInt(AntiAliasingKey, (int)settings.AntiAliasing);
            PlayerPrefs.SetInt(PostEffectsKey, settings.PostEffects ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}