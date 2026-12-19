using System;
using System.Threading;
using Core.Scenes;
using Core.Ui;
using Cysharp.Threading.Tasks;
using MessagePipe;

namespace Core.Windows
{
    public sealed class LoadingPresenter : PresenterBase<ILoadingView>
    {
        private readonly ISubscriber<SceneLoadProgress> _progressSubscriber;
        private readonly ISubscriber<SceneLoadCompleted> _completedSubscriber;
        private IDisposable _subscription;

        public LoadingPresenter(
            ISubscriber<SceneLoadProgress> progressSubscriber,
            ISubscriber<SceneLoadCompleted> completedSubscriber)
        {
            _progressSubscriber = progressSubscriber;
            _completedSubscriber = completedSubscriber;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            var bag = DisposableBag.CreateBuilder();
            _progressSubscriber.Subscribe(msg => View.SetProgress(msg.Value)).AddTo(bag);
            _completedSubscriber.Subscribe(_ => View.SetStatus("Готово")).AddTo(bag);
            _subscription = bag.Build();

            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            _subscription?.Dispose();
            return base.HideAsync(ct);
        }
    }
}