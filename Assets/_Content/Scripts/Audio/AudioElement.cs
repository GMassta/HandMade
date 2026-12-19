using System;
using FMODUnity;

namespace _Content.Scripts.Audio
{
    [Serializable]
    public struct AudioElement
    {
        public string AudioName;
        public EventReference AudioClip;
    }
}