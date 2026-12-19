using System;
using System.Collections.Generic;

namespace Core.Ui
{
    public sealed class WindowRegistration
    {
        public Type PresenterType { get; }
        public Type ViewType { get; }
        public string AddressableKey { get; }
        public bool IsPopup { get; }

        public WindowRegistration(Type presenterType, Type viewType, string addressableKey, bool isPopup)
        {
            PresenterType = presenterType;
            ViewType = viewType;
            AddressableKey = addressableKey;
            IsPopup = isPopup;
        }
    }

    public sealed class WindowRegistry : IWindowRegistry
    {
        private readonly Dictionary<string, WindowRegistration> _windows = new();

        public void Register(string windowId, WindowRegistration registration)
        {
            // Повторная регистрация допустима: скоуп сцены пересоздаётся при каждом входе в сцену
            _windows[windowId] = registration;
        }

        public WindowRegistration Get(string windowId)
        {
            return !_windows.TryGetValue(windowId, out var registration)
                ? throw new KeyNotFoundException($"Окно '{windowId}' не зарегистрировано. Вызовите RegisterWindow/RegisterPopup в LifetimeScope.")
                : registration;
        }
    }
}