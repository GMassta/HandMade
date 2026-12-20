using System;
using System.Threading;
using Core._Content.Scripts.Core.Loading;
using Core.Bootstrap;
using Core.Ui;
using Cysharp.Threading.Tasks;
using VContainer;

namespace Core.Scenes.SceneTranslation
{
    public sealed class SceneTransitionService : ISceneTransitionService
    {
        private readonly IUIService _uiService;
        private readonly ITransitionArgs _transitionArgs;
        private readonly ISceneLoadingService _sceneLoadingService;
        private readonly ISceneInitialization _sceneInitialization;
        private readonly ILoadingProgress _loadingProgress;
        private readonly CoreSettings _settings;

        public SceneTransitionService(
            IUIService uiService,
            ITransitionArgs transitionArgs,
            ISceneLoadingService sceneLoadingService,
            ISceneInitialization sceneInitialization,
            ILoadingProgress loadingProgress,
            CoreSettings settings)
        {
            _uiService = uiService;
            _transitionArgs = transitionArgs;
            _sceneLoadingService = sceneLoadingService;
            _sceneInitialization = sceneInitialization;
            _loadingProgress = loadingProgress;
            _settings = settings;
        }

        public UniTask TransitionToAsync(string sceneId, CancellationToken ct = default)
        {
            _transitionArgs.Clear();
            return TransitionCoreAsync(sceneId, ct);
        }

        public UniTask TransitionToAsync<TArgs>(string sceneId, TArgs args, CancellationToken ct = default)
            where TArgs : class
        {
            _transitionArgs.Clear();
            _transitionArgs.Set(args);
            return TransitionCoreAsync(sceneId, ct);
        }

        private async UniTask TransitionCoreAsync(string sceneId, CancellationToken ct)
        {
            _loadingProgress.Reset();

            var loadingWindow = await _uiService.ShowLoadingAsync(CoreWindowIds.Loading, null, ct);
            await UniTask.DelayFrame(2, PlayerLoopTiming.PostLateUpdate, ct);

            await _uiService.CloseAllPopupsAsync(ct);
            await _uiService.CloseMainAsync(ct);

            await _sceneLoadingService.LoadSceneAsync(sceneId, _loadingProgress.CreatePhase(_settings.ScenePhaseWeight), ct);

            var definition = _sceneLoadingService.CurrentDefinition;
            var sceneScope = _sceneLoadingService.CurrentSceneScope;
            var sceneResolver = sceneScope != null ? sceneScope.Container : null;

            await _sceneInitialization.RunAsync(sceneResolver, _loadingProgress.CreatePhase(1f - _settings.ScenePhaseWeight), ct);

            _loadingProgress.Complete();

            if (definition.HasMainUi)
            {
                if (sceneResolver == null)
                    throw new InvalidOperationException($"Сцена '{sceneId}' должна содержать активный наследник SceneLifetimeScope");

                await _uiService.ShowMainAsync(definition.MainWindowId, sceneResolver, ct);
            }

            await _uiService.CloseLoadingAsync(loadingWindow, ct);
        }
    }
}