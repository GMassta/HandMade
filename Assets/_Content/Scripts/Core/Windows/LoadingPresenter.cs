using System;
using System.Threading;
using Core.Bootstrap;
using Core.Scenes;
using Core.Ui;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;

namespace Core.Windows
{
    public sealed class LoadingPresenter : PresenterBase<ILoadingView>
    {
        private readonly ISubscriber<SceneLoadProgress> _progressSubscriber;
        private readonly ISubscriber<SceneLoadCompleted> _completedSubscriber;
        private readonly CoreSettings _settings;

        private IDisposable _subscription;
        private CancellationTokenSource _loopCancellation;
        private float _target;
        private float _display;
        private float _shownAt;

        public LoadingPresenter(
            ISubscriber<SceneLoadProgress> progressSubscriber,
            ISubscriber<SceneLoadCompleted> completedSubscriber,
            CoreSettings settings)
        {
            _progressSubscriber = progressSubscriber;
            _completedSubscriber = completedSubscriber;
            _settings = settings;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            var bag = DisposableBag.CreateBuilder();
            _progressSubscriber.Subscribe(msg => _target = Mathf.Max(_target, msg.Value)).AddTo(bag);
            _completedSubscriber.Subscribe(_ => View.SetStatus("Готово")).AddTo(bag);
            _subscription = bag.Build();

            _target = 0f;
            _display = 0f;
            _shownAt = Time.unscaledTime;
            View.SetProgress(0f);

            _loopCancellation = new CancellationTokenSource();
            SmoothLoopAsync(_loopCancellation.Token).Forget();

            return base.ShowAsync(ct);
        }

        public override async UniTask HideAsync(CancellationToken ct = default)
        {
            _target = 1f;

            try
            {
                await UniTask.WaitUntil(() => _display >= 1f, PlayerLoopTiming.Update, ct);
                await WaitMinimumShowTimeAsync(ct);
            }
            finally
            {
                _loopCancellation?.Cancel();
                _loopCancellation?.Dispose();
                _loopCancellation = null;

                _subscription?.Dispose();
                _subscription = null;
            }

            await base.HideAsync(ct);
        }

        private async UniTaskVoid SmoothLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                var factor = 1f - Mathf.Exp(-Mathf.Max(0.01f, _settings.ProgressSmoothSpeed) * Time.unscaledDeltaTime);
                _display = Mathf.Lerp(_display, _target, factor);

                if (_target >= 1f && 1f - _display < 0.001f)
                    _display = 1f;

                View.SetProgress(_display);
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }
        }

        private async UniTask WaitMinimumShowTimeAsync(CancellationToken ct)
        {
            var remaining = _settings.MinLoadingSeconds - (Time.unscaledTime - _shownAt);
            if (remaining > 0f)
                await UniTask.Delay(TimeSpan.FromSeconds(remaining), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, ct);
        }
    }
}