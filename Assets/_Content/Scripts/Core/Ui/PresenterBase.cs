using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Ui
{
    public abstract class PresenterBase<TView> : IPresenter<TView> where TView : IView
    {
        protected TView View { get; private set; }

        IView IPresenter.View => View;

        public void AttachView(TView view) => View = view;
        void IPresenter.AttachView(IView view) => AttachView((TView)view);

        public virtual UniTask ShowAsync(CancellationToken ct = default) => View.PlayShowAnimation(ct);
        public virtual UniTask HideAsync(CancellationToken ct = default) => View.PlayHideAnimation(ct);
    }
}