using System;
using System.Threading;
using Core.Ui;
using Core.Utils;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.ZoneNavigation
{
    public sealed class ZoneNavigationController : IStartable, IDisposable
    {
        private readonly IUIService _ui;
        private readonly IObjectResolver _resolver;
        private readonly CancellationTokenSource _cts = new();

        private IPopupPresenter _window;

        public ZoneNavigationController(IUIService ui, IObjectResolver resolver)
        {
            _ui = ui;
            _resolver = resolver;
        }

        public void Start() => OpenAsync(_cts.Token).Forget();

        public void Dispose()
        {
            _cts.Cancel();

            if (_window != null)
                _ui.ClosePopupAsync(_window).Forget();

            _window = null;
            _cts.Dispose();
        }

        private async UniTaskVoid OpenAsync(CancellationToken ct)
        {
            try
            {
                _window = await _ui.ShowPopupAsync(ZoneNavigationPresenter.WindowId, _resolver, ct);
            }
            catch (OperationCanceledException) { }
            catch (Exception)
            {
                CoreLog.Warning($"{nameof(ZoneNavigationController)}: не удалось открыть окно навигации зон");
            }
        }
    }
}