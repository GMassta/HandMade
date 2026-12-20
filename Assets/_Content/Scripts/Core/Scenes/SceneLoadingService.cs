using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;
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
            _completedPublisher = completedPublisher;
        }

        public async UniTask LoadSceneAsync(string sceneId, IProgress<float> progress = null, CancellationToken ct = default)
        {
            var definition = _catalog.GetById(sceneId);

            if (!string.IsNullOrEmpty(CurrentSceneId))
                await UnloadCurrentAsync(ct);

            using (LifetimeScope.EnqueueParent(_rootScope))
            {
                var handle = definition.SceneReference.LoadSceneAsync(LoadSceneMode.Additive);
                var reporter = Progress.Create<float>(value => progress?.Report(Mathf.Clamp01(value)));

                _currentSceneInstance = await handle.ToUniTask(reporter, PlayerLoopTiming.Update, ct);
            }

            CurrentDefinition = definition;
            CurrentSceneScope = LifetimeScope.Find<SceneLifetimeScope>(_currentSceneInstance.Scene);
            CurrentSceneId = sceneId;

            await UniTask.NextFrame(PlayerLoopTiming.Update, ct);

            progress?.Report(1f);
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