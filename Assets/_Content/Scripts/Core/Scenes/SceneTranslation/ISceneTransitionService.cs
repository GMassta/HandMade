using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Scenes.SceneTranslation
{
    public interface ISceneTransitionService
    {
        UniTask TransitionToAsync(string sceneId, CancellationToken ct = default);
        UniTask TransitionToAsync<TArgs>(string sceneId, TArgs args, CancellationToken ct = default) where TArgs : class;
    }
}