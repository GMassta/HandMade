using System.Collections.Generic;
using _Content.Scripts.Gameplay.Settings;
using _Content.Scripts.Utils;
using FMOD.Studio;
using UnityEngine;
using VContainer.Unity;

namespace _Content.Scripts.Audio
{
    public class AudioService : IInitializable
    {
        private readonly MusicSettings _musicSettings;
        private readonly SfxSettings _sfxSettings;

        private Dictionary<string, EventInstance> _ambients;
        private FMODManager _fmodManager;
        private Vector3 _position;

        public AudioService(MusicSettings musicSettings, SfxSettings sfxSettings)
        {
            _musicSettings = musicSettings;
            _sfxSettings = sfxSettings;
        }

        public void Initialize()
        {
            _ambients = new Dictionary<string, EventInstance>();

            _fmodManager = new FMODManager();
            _fmodManager.Initialize();
        }

        public void PlayMusic(string key)
        {
            if (!_musicSettings.Musics.TryGetValue(key, out var music)) return;
            _fmodManager.PlayPersistentSound(music);
        }

        public void PlayAmbient(string key)
        {
            if (!_sfxSettings.Sfx.TryGetValue(key, out var sfx)) return;
            _ambients.Add(key, _fmodManager.PlaySound(sfx, _position));
        }

        public void StopAmbient(string key)
        {
            if (!_sfxSettings.Sfx.TryGetValue(key, out var sfx)) return;
            _ambients.Remove(key);
        }

        public void UpdateAmbient(string key, string param, float value)
        {
            if (!_ambients.TryGetValue(key, out var ambient)) return;
            ambient.setParameterByName(param, value);
        }

        public void PlaySound(string key)
        {
            if (!_sfxSettings.Sfx.TryGetValue(key, out var sfx)) return;
            _fmodManager.PlaySound(sfx, _position);
        }

        public void PlaySound(string key, Vector2 position)
        {
            if (!_sfxSettings.Sfx.TryGetValue(key, out var sfx)) return;
            _fmodManager.PlaySound(sfx, position);
        }

        public void SetSfxVolume(float volume) => _fmodManager.SetSFXVolume(volume);
        public void SetMusicVolume(float volume) => _fmodManager.SetMusicVolume(volume);

        public void StopSounds() => _fmodManager.StopAllSounds();
    }
}