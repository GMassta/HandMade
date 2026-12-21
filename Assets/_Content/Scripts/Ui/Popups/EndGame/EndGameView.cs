using System;
using System.Threading;
using Core.Ui;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Popups.EndGame
{
    public sealed class EndGameView : ViewBase, IEndGameView
    {
        private const string RootHiddenClass = "end-game--hidden";
        private const string ContentHiddenClass = "end-game__content--hidden";
        private const int ShowDurationMs = 440;
        private const int HideDurationMs = 320;

        private VisualElement _root;
        private VisualElement _content;

        public event Action ExitClicked;

        protected override void OnVisualAttached()
        {
            _root = Root.Q<VisualElement>("end-game");
            _content = Root.Q<VisualElement>("content");
            Root.Q<Button>("btn-exit").clicked += () => ExitClicked?.Invoke();
        }

        public override async UniTask PlayShowAnimation(CancellationToken ct = default)
        {
            Root.style.display = DisplayStyle.Flex;
            _root.AddToClassList(RootHiddenClass);
            _content.AddToClassList(ContentHiddenClass);

            await UniTask.NextFrame(ct);

            _root.RemoveFromClassList(RootHiddenClass);
            _content.RemoveFromClassList(ContentHiddenClass);

            await UniTask.Delay(ShowDurationMs, DelayType.UnscaledDeltaTime, cancellationToken: ct);
        }

        public override async UniTask PlayHideAnimation(CancellationToken ct = default)
        {
            _root.AddToClassList(RootHiddenClass);
            _content.AddToClassList(ContentHiddenClass);

            await UniTask.Delay(HideDurationMs, DelayType.UnscaledDeltaTime, cancellationToken: ct);

            Root.style.display = DisplayStyle.None;
        }
    }
}