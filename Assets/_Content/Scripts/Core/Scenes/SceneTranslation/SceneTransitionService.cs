using System.Threading;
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
        private readonly IObjectResolver _rootResolver;

        public SceneTransitionService(
            IUIService uiService,
            ITransitionArgs transitionArgs,
            ISceneLoadingService sceneLoadingService,
            IObjectResolver rootResolver)
        {
            _uiService = uiService;
            _transitionArgs = transitionArgs;
            _sceneLoadingService = sceneLoadingService;
            _rootResolver = rootResolver;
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
            var loadingWindow = await _uiService.ShowLoadingAsync(CoreWindowIds.Loading, null, ct);

            await _uiService.CloseAllPopupsAsync(ct);
            await _uiService.CloseMainAsync(ct);

            await _sceneLoadingService.LoadSceneAsync(sceneId, ct);

            var definition = _sceneLoadingService.CurrentDefinition;
            if (definition.HasMainUi)
            {
                var sceneScope = _sceneLoadingService.CurrentSceneScope;
                var resolver = sceneScope != null ? sceneScope.Container : _rootResolver;
                await _uiService.ShowMainAsync(definition.MainWindowId, resolver, ct);
            }

            await _uiService.CloseLoadingAsync(loadingWindow, ct);
        }
    }
}