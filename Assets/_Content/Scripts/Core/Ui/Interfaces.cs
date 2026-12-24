using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;
using VContainer;

namespace Core.Ui
{
    public interface IWindowFactory
    {
        UniTask<TPresenter> CreateAsync<TPresenter>(
            string addressableKey, IObjectResolver resolver = null, CancellationToken ct = default)
            where TPresenter : class, IPresenter;

        UniTask<IPresenter> CreateAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default);
    }

    public interface IWindowRegistry
    {
        void Register(string windowId, WindowRegistration registration);
        WindowRegistration Get(string windowId);
    }

    public interface IUIService
    {
        IPopupPresenter TopPopup { get; }
        
        UniTask<IPresenter> ShowMainAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default);
        UniTask CloseMainAsync(IPresenter presenter, CancellationToken ct = default);
        UniTask CloseMainAsync(CancellationToken ct = default);

        UniTask<IPresenter> ShowLoadingAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default);
        UniTask CloseLoadingAsync(IPresenter presenter, CancellationToken ct = default);

        UniTask<IPopupPresenter> ShowPopupAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default);
        UniTask ClosePopupAsync(IPopupPresenter presenter, CancellationToken ct = default);
        UniTask CloseAllPopupsAsync(CancellationToken ct = default);
    }

    public interface IUIRootProvider
    {
        IReadOnlyDictionary<UILayer, VisualElement> Layers { get; }
        UIDocument UIDocument { get; }
    }

    public interface IView
    {
        VisualElement Root { get; }
        void AttachVisual(VisualTreeAsset asset);
        UniTask PlayShowAnimation(CancellationToken ct = default);
        UniTask PlayHideAnimation(CancellationToken ct = default);
    }

    public interface ILoadingView : IView
    {
        void SetProgress(float value);
        void SetStatus(string status);
    }

    public enum UILayer { Main, Popup, Loading }

    public interface IPresenter
    {
        IView View { get; }
        void AttachView(IView view);
        UniTask ShowAsync(CancellationToken ct = default);
        UniTask HideAsync(CancellationToken ct = default);
    }

    public interface IPresenter<TView> : IPresenter where TView : IView
    {
        new void AttachView(TView view);
    }

    public interface IPopupPresenter : IPresenter { }
    
    public interface INonModalPopupPresenter : IPopupPresenter { }
}