using System;
using Core.Scenes;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;

namespace Core._Content.Scripts.Core.Loading
{
    public sealed class LoadingProgress : ILoadingProgress
    {
        private readonly IPublisher<SceneLoadProgress> _publisher;

        private float _offset;
        private float _value;

        public LoadingProgress(IPublisher<SceneLoadProgress> publisher) => _publisher = publisher;

        public void Reset()
        {
            _offset = 0f;
            _value = 0f;
            _publisher.Publish(new SceneLoadProgress(0f));
        }

        public IProgress<float> CreatePhase(float weight)
        {
            var start = _offset;
            var slice = Mathf.Clamp01(weight);
            _offset += slice;

            return Progress.Create<float>(value => Report(start + Mathf.Clamp01(value) * slice));
        }

        public void Complete() => Report(1f);

        private void Report(float value)
        {
            if (value <= _value)
                return;

            _value = value;
            _publisher.Publish(new SceneLoadProgress(_value));
        }
    }
}