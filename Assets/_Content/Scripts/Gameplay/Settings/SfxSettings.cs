using System.Collections.Generic;
using System.Linq;
using _Content.Scripts.Audio;
using FMODUnity;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Settings
{
    [CreateAssetMenu(fileName = "SfxSettings", menuName = "Audio/SfxSettings", order = 0)]
    public class SfxSettings : ScriptableObject
    {
        [SerializeField] private AudioElement[] sfx;
        private Dictionary<string, EventReference> _sfx;

        public Dictionary<string, EventReference> Sfx =>
            _sfx ??= sfx.ToDictionary(k => k.AudioName, v => v.AudioClip);
    }
}