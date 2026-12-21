using System;
using System.Collections.Generic;
using System.Linq;

namespace _Content.Scripts.Gameplay.Settings
{
    public sealed class SettingsService : ISettingsService
    {
        private readonly ISettingsStorage _storage;
        private readonly ISettingsApplier[] _appliers;

        private GameSettings _saved;

        public GameSettings Current { get; private set; }
        public GameSettings Saved => _saved.Clone();

        public event Action<GameSettings> Changed;

        public SettingsService(ISettingsStorage storage, IEnumerable<ISettingsApplier> appliers)
        {
            _storage = storage;
            _appliers = appliers.ToArray();
            _saved = storage.Load();
            Current = _saved.Clone();
        }

        public void Apply(GameSettings settings)
        {
            Current = settings.Clone();

            foreach (var applier in _appliers)
                applier.Apply(Current);

            Changed?.Invoke(Current);
        }

        public void Commit()
        {
            _saved = Current.Clone();
            _storage.Save(_saved);
        }

        public void Cancel() => Apply(_saved.Clone());
    }
}