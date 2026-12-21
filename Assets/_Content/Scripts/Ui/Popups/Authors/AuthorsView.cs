using System;
using System.Threading;
using Core.Ui;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Popups.Authors
{
    public sealed class AuthorsView : ViewBase, IAuthorsView
    {
        private const float ScrollSpeed = 70f;

        private VisualElement _viewport;
        private VisualElement _content;
        private Tweener _scroll;
        private float _offset;

        public event Action BackClicked;

        protected override void OnVisualAttached()
        {
            _viewport = Root.Q<VisualElement>("viewport");
            _content = Root.Q<VisualElement>("content");
            Root.Q<Button>("btn-back").clicked += () => BackClicked?.Invoke();
        }

        public override async UniTask PlayShowAnimation(CancellationToken ct = default)
        {
            Root.style.display = DisplayStyle.Flex;
            await UniTask.NextFrame(ct);
            RestartScroll();
        }

        public override UniTask PlayHideAnimation(CancellationToken ct = default)
        {
            StopScroll();
            Root.style.display = DisplayStyle.None;
            return UniTask.CompletedTask;
        }

        private void RestartScroll()
        {
            StopScroll();

            var start = _viewport.resolvedStyle.height;
            var end = -_content.resolvedStyle.height;
            var distance = start - end;

            if (distance <= 0f)
                return;

            _offset = start;
            ApplyOffset();

            _scroll = DOTween.To(() => _offset, SetOffset, end, distance / ScrollSpeed)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(true);
        }

        private void StopScroll()
        {
            _scroll?.Kill();
            _scroll = null;
        }

        private void SetOffset(float value)
        {
            _offset = value;
            ApplyOffset();
        }

        private void ApplyOffset() => _content.style.translate = new Translate(0, _offset);
    }
}