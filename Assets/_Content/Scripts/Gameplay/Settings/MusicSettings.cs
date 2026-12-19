using System.Collections.Generic;
using System.Linq;
using _Content.Scripts.Audio;
using FMODUnity;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Settings
{
    [CreateAssetMenu(fileName = "MusicSettings", menuName = "Audio/MusicSettings", order = 0)]
    public class MusicSettings : ScriptableObject
    {
        [SerializeField] private AudioElement[] musics;
        private Dictionary<string, EventReference> _musics;

        public Dictionary<string, EventReference> Musics =>
            _musics ??= musics.ToDictionary(k => k.AudioName, v => v.AudioClip);
    }
}