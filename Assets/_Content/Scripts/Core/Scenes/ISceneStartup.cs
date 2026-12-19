using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core.Scenes
{
    public interface ISceneStartup
    {
        UniTask WaitStartupAsync(CancellationToken ct = default);
    }
}