using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer;

namespace Core.Ui
{
    public class WindowFactory : IWindowFactory
    {
        private static readonly Dictionary<Type, Type> ViewTypeCache = new();

        private readonly IObjectResolver _rootResolver;
        private readonly IWindowRegistry _registry;

        public WindowFactory(IObjectResolver rootResolver, IWindowRegistry registry)
        {
            _rootResolver = rootResolver;
            _registry = registry;
        }

        public async UniTask<TPresenter> CreateAsync<TPresenter>(
            string addressableKey, IObjectResolver resolver = null, CancellationToken ct = default)
            where TPresenter : class, IPresenter
        {
            var presenter = await CreateCoreAsync(
                typeof(TPresenter), GetViewType(typeof(TPresenter)), addressableKey, resolver ?? _rootResolver, ct);
            return (TPresenter)presenter;
        }

        public async UniTask<IPresenter> CreateAsync(
            string windowId, IObjectResolver resolver = null, CancellationToken ct = default)
        {
            var registration = _registry.Get(windowId);
            return await CreateCoreAsync(
                registration.PresenterType, registration.ViewType, registration.AddressableKey, resolver ?? _rootResolver, ct);
        }

        private static async UniTask<IPresenter> CreateCoreAsync(
            Type presenterType, Type viewType, string addressableKey, IObjectResolver resolver, CancellationToken ct)
        {
            var asset = await Addressables
                .LoadAssetAsync<VisualTreeAsset>(addressableKey)
                .ToUniTask(cancellationToken: ct);

            var view = (IView)resolver.Resolve(viewType);
            view.AttachVisual(asset);

            var presenter = (IPresenter)resolver.Resolve(presenterType);
            presenter.AttachView(view);

            return presenter;
        }

        internal static Type GetViewType(Type presenterType)
        {
            if (ViewTypeCache.TryGetValue(presenterType, out var cached))
                return cached;

            var presenterInterface = presenterType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IPresenter<>));

            if (presenterInterface == null)
                throw new InvalidOperationException(
                    $"{presenterType.Name} должен реализовывать IPresenter<TView>");

            var viewType = presenterInterface.GetGenericArguments()[0];
            ViewTypeCache[presenterType] = viewType;
            return viewType;
        }
    }
}