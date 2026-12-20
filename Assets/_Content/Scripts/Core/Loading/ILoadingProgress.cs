using System;

namespace Core._Content.Scripts.Core.Loading
{
    public interface ILoadingProgress
    {
        void Reset();
        IProgress<float> CreatePhase(float weight);
        void Complete();
    }
}