using System;
using System.Collections.Generic;

namespace Core.Scenes.SceneTranslation
{
    public class TransitionArgs : ITransitionArgs
    {
        private readonly Dictionary<Type, object> _values = new();

        public void Set<TArgs>(TArgs args) where TArgs : class
            => _values[typeof(TArgs)] = args;

        public TArgs Take<TArgs>() where TArgs : class
        {
            if (!_values.TryGetValue(typeof(TArgs), out var value))
                return null;

            _values.Remove(typeof(TArgs));
            return (TArgs)value;
        }

        public void Clear() => _values.Clear();
    }
}