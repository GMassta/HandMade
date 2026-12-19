using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Core.Scenes
{
    [CreateAssetMenu(fileName = "SceneDefinition", menuName = "Core/Scenes/SceneDefinition")]
    public class SceneDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string SceneId;
        public string DisplayName;

        [Header("Addressable")]
        public AssetReference SceneReference;

        [Header("UI")]
        public bool HasMainUi;
        public string MainWindowId;
    }
}