using UnityEngine;

namespace _Content.Scripts.Gameplay.Settings
{
    public sealed class AudioSettingsApplier : ISettingsApplier
    {
        private const string MusicBusPath = "bus:/Music";
        private const string SfxBusPath = "bus:/SFX";

        public void Apply(GameSettings settings)
        {
            SetBusVolume(MusicBusPath, settings.MusicVolume);
            SetBusVolume(SfxBusPath, settings.SfxVolume);
        }

        private static void SetBusVolume(string path, float volume)
        {
            var bus = FMODUnity.RuntimeManager.GetBus(path);

            if (!bus.isValid())
                return;

            bus.setVolume(Mathf.Clamp01(volume));
        }
    }
}