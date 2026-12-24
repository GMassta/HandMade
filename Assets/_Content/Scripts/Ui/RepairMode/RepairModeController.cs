using System;
using System.Threading;
using _Content.Scripts.Gameplay.GameZones;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.RepairMode
{
    public sealed class RepairModeController : IStartable, IDisposable
    {
        private readonly IWorkbenchCameraModeService _mode;
        private readonly IUIService _ui;
        private readonly IObjectResolver _resolver;
        private readonly CancellationTokenSource _cts = new();

        private IPopupPresenter _window;
        private bool _desired;
        private bool _switching;

        public RepairModeController(IWorkbenchCameraModeService mode, IUIService ui, IObjectResolver resolver)
        {
            _mode = mode;
            _ui = ui;
            _resolver = resolver;
        }

        public void Start() => _mode.ModeChanged += OnModeChanged;

        public void Dispose()
        {
            _mode.ModeChanged -= OnModeChanged;
            _cts.Cancel();

            if (_window != null)
                _ui.ClosePopupAsync(_window).Forget();

            _window = null;
            _cts.Dispose();
        }

        private void OnModeChanged(WorkbenchCameraMode mode) =>
            SwitchAsync(mode == WorkbenchCameraMode.Inspect, _cts.Token).Forget();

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
                        _window = await _ui.ShowPopupAsync(RepairModePresenter.WindowId, _resolver, ct);
                    else
                        await CloseAsync(ct);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception)
            {
                CoreLog.Warning($"{nameof(RepairModeController)}: не удалось открыть окно режима ремонта");
                _mode.ExitInspect();
            }
            finally
            {
                _switching = false;
            }
        }

        private async UniTask CloseAsync(CancellationToken ct)
        {
            var window = _window;
            _window = null;
            await _ui.ClosePopupAsync(window, ct);
        }
    }
}