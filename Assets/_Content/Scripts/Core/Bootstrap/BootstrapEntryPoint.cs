using System.Threading;
using Core.Scenes.SceneTranslation;
using UnityEngine;
using VContainer.Unity;

namespace Core.Bootstrap
{
    public class BootstrapEntryPoint : IAsyncStartable
    {
        private readonly ISceneTransitionService _sceneTransitionService;
        private readonly CoreSettings _settings;

        public BootstrapEntryPoint(ISceneTransitionService sceneTransitionService, CoreSettings settings)
        {
            _sceneTransitionService = sceneTransitionService;
            _settings = settings;
        }

        public async Awaitable StartAsync(CancellationToken ct = new())
        {
            await _sceneTransitionService.TransitionToAsync(_settings.FirstSceneId, ct);
        }
    }
}