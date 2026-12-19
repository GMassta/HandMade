using Core.Scenes;
using UnityEngine;

namespace Core.Bootstrap
{
    [CreateAssetMenu(fileName = "CoreSettings", menuName = "Core/CoreSettings", order = 0)]
    public class CoreSettings : ScriptableObject
    {
        [SerializeField] private SceneCatalog sceneCatalog;
        [SerializeField] private string firstSceneId;
        [SerializeField] private string loadingWindowKey = "Core/Loading";

        public SceneCatalog SceneCatalog => sceneCatalog;
        public string FirstSceneId => firstSceneId;
        public string LoadingWindowKey => loadingWindowKey;

        private void OnValidate()
        {
            if (sceneCatalog == null)
                Utils.CoreLog.Warning($"{name}: не назначен SceneCatalog");
            if (string.IsNullOrEmpty(firstSceneId))
                Utils.CoreLog.Warning($"{name}: не задан FirstSceneId");
        }
    }
}