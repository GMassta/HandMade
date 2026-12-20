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

        [Header("Progress")]
        [SerializeField, Range(0.05f, 0.95f)] private float scenePhaseWeight = 0.35f;
        [SerializeField] private float estimatedInitializationSeconds = 3f;
        [SerializeField, Range(0.5f, 0.99f)] private float estimatedCeiling = 0.95f;

        [Header("Loading Window")]
        [SerializeField] private float minLoadingSeconds = 0.8f;
        [SerializeField] private float progressSmoothSpeed = 6f;

        public SceneCatalog SceneCatalog => sceneCatalog;
        public string FirstSceneId => firstSceneId;
        public string LoadingWindowKey => loadingWindowKey;
        public float ScenePhaseWeight => scenePhaseWeight;
        public float EstimatedInitializationSeconds => estimatedInitializationSeconds;
        public float EstimatedCeiling => estimatedCeiling;
        public float MinLoadingSeconds => minLoadingSeconds;
        public float ProgressSmoothSpeed => progressSmoothSpeed;

        private void OnValidate()
        {
            if (sceneCatalog == null)
                Utils.CoreLog.Warning($"{name}: не назначен SceneCatalog");
            if (string.IsNullOrEmpty(firstSceneId))
                Utils.CoreLog.Warning($"{name}: не задан FirstSceneId");
        }
    }
}