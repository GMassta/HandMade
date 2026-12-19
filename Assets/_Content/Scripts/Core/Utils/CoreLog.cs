using UnityEngine;

namespace Core.Utils
{
    public static class CoreLog
    {
        private const string Prefix = "[Core] ";

        public static void Log(string message) => Debug.Log(Prefix + message);
        public static void Warning(string message) => Debug.LogWarning(Prefix + message);
        public static void Error(string message) => Debug.LogError(Prefix + message);
    }
}