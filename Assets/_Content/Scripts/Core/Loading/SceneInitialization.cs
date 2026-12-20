using System;
using System.Threading;
using Core.Bootstrap;
using Core.Scenes;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Core._Content.Scripts.Core.Loading
{
    public sealed class SceneInitialization : ISceneInitialization
    {
        private readonly CoreSettings _settings;

        public SceneInitialization(CoreSettings settings) => _settings = settings;

        public async UniTask RunAsync(IObjectResolver sceneResolver, IProgress<float> progress, CancellationToken ct = default)
        {
            if (sceneResolver != null && sceneResolver.TryResolve<ISceneInitializer>(out var initializer))
            {
                await initializer.InitializeAsync(progress, ct);
                progress.Report(1f);
                return;
            }

            if (sceneResolver != null && sceneResolver.TryResolve<ISceneStartup>(out var startup))
            {
                await EstimateAsync(startup.WaitStartupAsync(ct), progress, ct);
                progress.Report(1f);
                return;
            }

            progress.Report(1f);
        }

        private async UniTask EstimateAsync(UniTask wait, IProgress<float> progress, CancellationToken ct)
        {
            var duration = Mathf.Max(0.01f, _settings.EstimatedInitializationSeconds);
            var ceiling = Mathf.Clamp01(_settings.EstimatedCeiling);
            var elapsed = 0f;

            while (!wait.Status.IsCompleted())
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                progress.Report((1f - Mathf.Pow(1f - t, 2f)) * ceiling);
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }

            await wait;
        }
    }
}