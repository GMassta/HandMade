using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace Core.Scenes
{
    public interface ISceneLoadingService
    {
        string CurrentSceneId { get; }
        SceneDefinition CurrentDefinition { get; }
        LifetimeScope CurrentSceneScope { get; }
        UniTask LoadSceneAsync(string sceneId, IProgress<float> progress = null, CancellationToken ct = default);
    }
}