using System;
using System.Threading;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.Save;
using Core.Ui;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.Popups.EndGame
{
    public sealed class EndGameController : IStartable, IDisposable
    {
        private readonly IGameFlowService _flow;
        private readonly IUIService _uiService;
        private readonly ISaveService _saveService;
        private readonly IObjectResolver _resolver;
        private readonly CancellationTokenSource _cts = new();

        private bool _isShowing;

        public EndGameController(
            IGameFlowService flow,
            IUIService uiService,
            IObjectResolver resolver,
            ISaveService saveService)
        {
            _flow = flow;
            _uiService = uiService;
            _resolver = resolver;
            _saveService = saveService;
        }

        public void Start() => _flow.StateChanged += OnStateChanged;

        public void Dispose()
        {
            _flow.StateChanged -= OnStateChanged;
            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnStateChanged(GameState state)
        {
            if (state != GameState.GameOver)
                return;

            ShowAsync(_cts.Token).Forget();
        }

        private async UniTaskVoid ShowAsync(CancellationToken ct)
        {
            if (_isShowing)
                return;

            _isShowing = true;
            try
            {
                _saveService.Delete();
                await _uiService.CloseAllPopupsAsync(ct);
                await _uiService.ShowPopupAsync(EndGamePresenter.WindowId, _resolver, ct);
            }
            catch (OperationCanceledException) { }
        }
    }
}