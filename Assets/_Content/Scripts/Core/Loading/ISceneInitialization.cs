using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;

namespace Core._Content.Scripts.Core.Loading
{
    public interface ISceneInitialization
    {
        UniTask RunAsync(IObjectResolver sceneResolver, IProgress<float> progress, CancellationToken ct = default);
    }
}