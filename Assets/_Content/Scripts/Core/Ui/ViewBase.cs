using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace Core.Ui
{
    public abstract class ViewBase : IView
    {
        public VisualElement Root { get; private set; }

        public void AttachVisual(VisualTreeAsset asset)
        {
            if (Root != null)
                throw new InvalidOperationException($"{GetType().Name}: визуал уже подключён");

            Root = asset.CloneTree();
            Root.style.flexGrow = 1;
            OnVisualAttached();
        }

        protected virtual void OnVisualAttached() { }

        public virtual UniTask PlayShowAnimation(CancellationToken ct = default)
        {
            Root.style.display = DisplayStyle.Flex;
            return UniTask.CompletedTask;
        }

        public virtual UniTask PlayHideAnimation(CancellationToken ct = default)
        {
            Root.style.display = DisplayStyle.None;
            return UniTask.CompletedTask;
        }
    }
}