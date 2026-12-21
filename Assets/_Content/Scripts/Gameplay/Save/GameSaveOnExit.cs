using System;
using _Content.Scripts.Gameplay.Flow;
using Core.Scenes;

namespace _Content.Scripts.Gameplay.Save
{
    public sealed class GameSaveOnExit : IDisposable
    {
        private readonly ISaveService _saveService;
        private readonly IGameFlowService _flow;
        private readonly ISceneLoadingService _sceneLoadingService;

        public GameSaveOnExit(
            ISaveService saveService,
            IGameFlowService flow,
            ISceneLoadingService sceneLoadingService)
        {
            _saveService = saveService;
            _flow = flow;
            _sceneLoadingService = sceneLoadingService;
        }

        public void Dispose()
        {
            if (_flow.State == GameState.GameOver)
                return;

            _saveService.Save(new GameSaveData
            {
                SavedAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                SceneId = _sceneLoadingService.CurrentSceneId
            });
        }
    }
}