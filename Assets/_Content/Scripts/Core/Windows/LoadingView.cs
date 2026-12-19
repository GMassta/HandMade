using Core.Ui;
using UnityEngine.UIElements;

namespace Core.Windows
{
    public sealed class LoadingView : ViewBase, ILoadingView
    {
        private Label _statusLabel;
        private ProgressBar _progressBar;

        protected override void OnVisualAttached()
        {
            _statusLabel = Root.Q<Label>("status-label");
            _progressBar = Root.Q<ProgressBar>("progress-bar");
        }

        public void SetProgress(float value)
        {
            if (_progressBar != null) _progressBar.value = value * 100f;
            if (_statusLabel != null) _statusLabel.text = $"Загрузка... {value:P0}";
        }

        public void SetStatus(string status)
        {
            if (_statusLabel != null) _statusLabel.text = status;
        }
    }
}