using System;
using System.Threading;
using _Content.Scripts.Gameplay.Dialogue;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.Dialogue
{
    public sealed class DialogueController : IStartable, IDisposable
    {
        private readonly IDialogueService _dialogue;
        private readonly IUIService _ui;
        private readonly IObjectResolver _resolver;
        private readonly IZoneLockService _locks;
        private readonly IGameplayInputArbiter _input;
        private readonly CancellationTokenSource _cts = new();

        private IPopupPresenter _window;
        private IDisposable _zoneLock;
        private IDisposable _inputBlock;
        private bool _desired;
        private bool _switching;

        public DialogueController(IDialogueService dialogue, IUIService ui, IObjectResolver resolver,
            IZoneLockService locks, IGameplayInputArbiter input)
        {
            _dialogue = dialogue;
            _ui = ui;
            _resolver = resolver;
            _locks = locks;
            _input = input;
        }

        public void Start()
        {
            _dialogue.Opened += OnOpened;
            _dialogue.Closed += OnClosed;
        }

        public void Dispose()
        {
            _dialogue.Opened -= OnOpened;
            _dialogue.Closed -= OnClosed;
            Release();

            if (_window != null)
                _ui.ClosePopupAsync(_window).Forget();

            _window = null;
            _cts.Cancel();
            _cts.Dispose();
        }

        private void OnOpened() => SwitchAsync(true, _cts.Token).Forget();

        private void OnClosed() => SwitchAsync(false, _cts.Token).Forget();

        private async UniTaskVoid SwitchAsync(bool open, CancellationToken ct)
        {
            _desired = open;
            if (_switching)
                return;

            _switching = true;
            try
            {
                while (_desired != (_window != null))
                {
                    if (_desired)
                        await OpenAsync(ct);
                    else
                        await CloseAsync(ct);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception)
            {
                CoreLog.Warning($"{nameof(DialogueController)}: не удалось открыть окно диалога");
                Release();
                _dialogue.Close();
            }
            finally
            {
                _switching = false;
            }
        }

        private async UniTask OpenAsync(CancellationToken ct)
        {
            var presenter = await _ui.ShowPopupAsync(DialoguePresenter.WindowId, _resolver, ct);
            _window = presenter;
            _zoneLock = _locks.Lock();
            _inputBlock = _input.Block();
        }

        private async UniTask CloseAsync(CancellationToken ct)
        {
            var window = _window;
            Release();
            _window = null;
            await _ui.ClosePopupAsync(window, ct);
        }

        private void Release()
        {
            _zoneLock?.Dispose();
            _zoneLock = null;
            _inputBlock?.Dispose();
            _inputBlock = null;
        }
    }
}