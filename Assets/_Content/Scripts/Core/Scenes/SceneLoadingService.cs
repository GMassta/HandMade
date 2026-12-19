using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Core.Scenes
{
    public class SceneLoadingService : ISceneLoadingService
    {
        private readonly SceneCatalog _catalog;
        private readonly LifetimeScope _rootScope;
        private readonly IPublisher<SceneLoadProgress> _progressPublisher;
        private readonly IPublisher<SceneLoadCompleted> _completedPublisher;

        private SceneInstance _currentSceneInstance;

        public string CurrentSceneId { get; private set; }
        public SceneDefinition CurrentDefinition { get; private set; }
        public LifetimeScope CurrentSceneScope { get; private set; }

        public SceneLoadingService(
            SceneCatalog catalog,
            LifetimeScope rootScope,
            IPublisher<SceneLoadProgress> progressPublisher,
            IPublisher<SceneLoadCompleted> completedPublisher)
        {
            _catalog = catalog;
            _rootScope = rootScope;
            _progressPublisher = progressPublisher;
            _completedPublisher = completedPublisher;
        }

        public async UniTask LoadSceneAsync(string sceneId, CancellationToken ct = default)
        {
            var definition = _catalog.GetById(sceneId);

            if (!string.IsNullOrEmpty(CurrentSceneId))
                await UnloadCurrentAsync(ct);

            using (LifetimeScope.EnqueueParent(_rootScope))
            {
                var handle = definition.SceneReference.LoadSceneAsync(LoadSceneMode.Additive);

                while (!handle.IsDone)
                {
                    _progressPublisher.Publish(new SceneLoadProgress(Math.Clamp(handle.PercentComplete, 0f, 0.9f)));
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }

                _currentSceneInstance = handle.Result;
            }

            CurrentDefinition = definition;
            CurrentSceneScope = LifetimeScope.Find<SceneLifetimeScope>(_currentSceneInstance.Scene);
            CurrentSceneId = sceneId;

            _progressPublisher.Publish(new SceneLoadProgress(1f));
            _completedPublisher.Publish(new SceneLoadCompleted(sceneId));
        }

        private async UniTask UnloadCurrentAsync(CancellationToken ct)
        {
            CurrentSceneScope = null;
            CurrentDefinition = null;
            await Addressables.UnloadSceneAsync(_currentSceneInstance).ToUniTask(cancellationToken: ct);
            CurrentSceneId = null;
        }
    }
}