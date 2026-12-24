using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Core.Utils;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;
using VContainer;

namespace Core.Ui
{
    public class UiService : IUIService
    {
        private readonly IWindowFactory _factory;
        private readonly IUIRootProvider _rootProvider;
        private readonly Stack<IPopupPresenter> _popupStack = new();

        private IPresenter _currentMain;
        private IPresenter _currentLoading;

        private IReadOnlyDictionary<UILayer, VisualElement> Layers => _rootProvider.Layers;
        public IPopupPresenter TopPopup => _popupStack.Count > 0 ? _popupStack.Peek() : null;
        
        private bool HasModalPopup => _popupStack.Any(p => p is not INonModalPopupPresenter);

        public UiService(IWindowFactory factory, IUIRootProvider rootProvider)
        {
            _factory = factory;
            _rootProvider = rootProvider;
        }

        public async UniTask<IPresenter> ShowMainAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default)
        {
            if (_currentMain != null)
                await CloseMainAsync(_currentMain, ct);

            var presenter = await _factory.CreateAsync(windowId, resolver, ct);
            Layers[UILayer.Main].Add(presenter.View.Root);
            await presenter.ShowAsync(ct);

            _currentMain = presenter;
            return presenter;
        }

        public async UniTask CloseMainAsync(IPresenter presenter, CancellationToken ct = default)
        {
            if (!ReferenceEquals(_currentMain, presenter)) return;

            await presenter.HideAsync(ct);
            Layers[UILayer.Main].Remove(presenter.View.Root);
            _currentMain = null;
        }

        public UniTask CloseMainAsync(CancellationToken ct = default)
            => _currentMain != null ? CloseMainAsync(_currentMain, ct) : UniTask.CompletedTask;

        public async UniTask<IPresenter> ShowLoadingAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default)
        {
            if (_currentLoading != null)
                await CloseLoadingAsync(_currentLoading, ct);

            var presenter = await _factory.CreateAsync(windowId, resolver, ct);
            Layers[UILayer.Loading].Add(presenter.View.Root);
            await presenter.ShowAsync(ct);

            _currentLoading = presenter;
            return presenter;
        }

        public async UniTask CloseLoadingAsync(IPresenter presenter, CancellationToken ct = default)
        {
            if (!ReferenceEquals(_currentLoading, presenter)) return;

            await presenter.HideAsync(ct);
            Layers[UILayer.Loading].Remove(presenter.View.Root);
            _currentLoading = null;
        }

        public async UniTask<IPopupPresenter> ShowPopupAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default)
        {
            var presenter = await _factory.CreateAsync(windowId, resolver, ct);
            if (presenter is not IPopupPresenter popupPresenter)
                throw new InvalidOperationException($"Окно '{windowId}' зарегистрировано не как попап");

            if (presenter is not INonModalPopupPresenter)
                Layers[UILayer.Main].style.display = DisplayStyle.None;

            Layers[UILayer.Popup].Add(presenter.View.Root);
            await popupPresenter.ShowAsync(ct);
            _popupStack.Push(popupPresenter);
            return popupPresenter;
        }

        public async UniTask ClosePopupAsync(IPopupPresenter presenter, CancellationToken ct = default)
        {
            if (!_popupStack.Contains(presenter)) return;

            if (!ReferenceEquals(_popupStack.Peek(), presenter))
            {
                CoreLog.Warning($"Попытка закрыть {presenter.GetType().Name} не с вершины стека попапов");
                return;
            }

            _popupStack.Pop();
            await presenter.HideAsync(ct);
            Layers[UILayer.Popup].Remove(presenter.View.Root);

            if (!HasModalPopup)
                Layers[UILayer.Main].style.display = DisplayStyle.Flex;
        }

        public async UniTask CloseAllPopupsAsync(CancellationToken ct = default)
        {
            while (_popupStack.Count > 0)
            {
                var presenter = _popupStack.Pop();
                await presenter.HideAsync(ct);
                Layers[UILayer.Popup].Remove(presenter.View.Root);
            }

            Layers[UILayer.Main].style.display = DisplayStyle.Flex;
        }
    }
}