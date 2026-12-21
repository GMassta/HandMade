using System;
using System.Threading;
using _Content.Scripts.Gameplay.Flow;
using Core.Ui;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.Popups.Pause
{
    public sealed class PauseController : IStartable, IDisposable
    {
        private readonly IGameFlowService _flow;
        private readonly IUIService _uiService;
        private readonly IObjectResolver _resolver;
        private readonly InputAction _pauseAction;
        private readonly CancellationTokenSource _cts = new();

        private IPauseMenuPresenter _pauseMenu;
        private bool _isSwitching;

        public PauseController(IGameFlowService flow, IUIService uiService, IObjectResolver resolver)
        {
            _flow = flow;
            _uiService = uiService;
            _resolver = resolver;
            _pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
        }

        public void Start()
        {
            _pauseAction.performed += OnPause;
            _pauseAction.Enable();
            _flow.StateChanged += OnStateChanged;
        }

        public void Dispose()
        {
            _flow.StateChanged -= OnStateChanged;
            _pauseAction.performed -= OnPause;
            _pauseAction.Disable();
            _pauseAction.Dispose();
            Detach();
            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnPause(InputAction.CallbackContext _)
        {
            var top = _uiService.TopPopup;

            if (top != null && !ReferenceEquals(top, _pauseMenu))
                return;

            if (_flow.State == GameState.Playing)
                _flow.Pause();
            else if (_flow.State == GameState.Paused)
                _flow.Resume();
        }

        private void OnResumeRequested() => _flow.Resume();

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.GameOver)
            {
                Detach();
                return;
            }

            SwitchAsync(state == GameState.Paused, _cts.Token).Forget();
        }

        private async UniTaskVoid SwitchAsync(bool open, CancellationToken ct)
        {
            if (_isSwitching)
                return;

            _isSwitching = true;
            try
            {
                if (open && _pauseMenu == null)
                {
                    var presenter = await _uiService.ShowPopupAsync(PauseMenuPresenter.WindowId, _resolver, ct);
                    _pauseMenu = (IPauseMenuPresenter)presenter;
                    _pauseMenu.ResumeRequested += OnResumeRequested;
                }
                else if (!open && _pauseMenu != null)
                {
                    var menu = _pauseMenu;
                    Detach();
                    await _uiService.ClosePopupAsync(menu, ct);
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                _isSwitching = false;
            }
        }

        private void Detach()
        {
            if (_pauseMenu == null)
                return;

            _pauseMenu.ResumeRequested -= OnResumeRequested;
            _pauseMenu = null;
        }
    }
}