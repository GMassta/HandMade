using System.Threading;
using _Content.Scripts.Gameplay.Dialogue;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.Dialogue
{
    public sealed class DialoguePresenter : PresenterBase<IDialogueView>, INonModalPopupPresenter
    {
        public const string WindowId = "Dialogue";

        private readonly IDialogueService _dialogue;

        public DialoguePresenter(IDialogueService dialogue) => _dialogue = dialogue;

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            _dialogue.Changed += Bind;
            View.OptionSelected += OnOptionSelected;
            View.Continued += OnContinued;
            Bind();
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            _dialogue.Changed -= Bind;
            View.OptionSelected -= OnOptionSelected;
            View.Continued -= OnContinued;
            return base.HideAsync(ct);
        }

        private void Bind()
        {
            View.SetSpeaker(_dialogue.SpeakerName);
            View.SetText(_dialogue.Text);
            View.SetOptions(_dialogue.Options);
        }

        private void OnOptionSelected(int index) => _dialogue.Select(index);

        private void OnContinued() => _dialogue.Continue();
    }
}