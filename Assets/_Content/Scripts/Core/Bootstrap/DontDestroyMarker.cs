using UnityEngine;

namespace Core.Bootstrap
{
    public class DontDestroyMarker : MonoBehaviour
    {
        private void Awake() => DontDestroyOnLoad(gameObject);
    }
}