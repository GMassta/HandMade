using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Scenes
{
    public interface ISceneInitializer
    {
        UniTask InitializeAsync(IProgress<float> progress, CancellationToken ct = default);
    }
}