using VContainer;

namespace Core.Ui
{
    public static class WindowRegistrationExtensions
    {
        public static void RegisterWindow<TPresenter, TView>(
            this IContainerBuilder builder, string windowId, string addressableKey)
            where TPresenter : class, IPresenter
            where TView : class, IView
            => Register<TPresenter, TView>(builder, windowId, addressableKey, isPopup: false);

        public static void RegisterPopup<TPresenter, TView>(
            this IContainerBuilder builder, string windowId, string addressableKey)
            where TPresenter : class, IPopupPresenter
            where TView : class, IView
            => Register<TPresenter, TView>(builder, windowId, addressableKey, isPopup: true);

        private static void Register<TPresenter, TView>(
            IContainerBuilder builder, string windowId, string addressableKey, bool isPopup)
            where TPresenter : class, IPresenter
            where TView : class, IView
        {
            var viewInterface = WindowFactory.GetViewType(typeof(TPresenter));

            builder.Register<TView>(Lifetime.Transient).As(viewInterface);
            builder.Register<TPresenter>(Lifetime.Transient);

            builder.RegisterBuildCallback(resolver =>
            {
                var registry = resolver.Resolve<IWindowRegistry>();
                registry.Register(windowId, new WindowRegistration(typeof(TPresenter), viewInterface, addressableKey, isPopup));
            });
        }
    }
}