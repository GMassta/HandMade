using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Settings
{
    public sealed class SceneSettingsInitializer : IStartable, IDisposable
    {
        private readonly ISettingsService _settings;
        private readonly CancellationTokenSource _cts = new();

        public SceneSettingsInitializer(ISettingsService settings) => _settings = settings;

        public void Start() => ApplyAsync(_cts.Token).Forget();

        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
        }

        private async UniTaskVoid ApplyAsync(CancellationToken ct)
        {
            try
            {
                await UniTask.NextFrame(ct);
                _settings.Apply(_settings.Current);
            }
            catch (OperationCanceledException) { }
        }
    }
}