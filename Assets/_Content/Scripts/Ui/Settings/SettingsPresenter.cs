using System.Threading;
using _Content.Scripts.Gameplay.Settings;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.Settings
{
    public sealed class SettingsPresenter : PresenterBase<ISettingsView>, IPopupPresenter
    {
        public const string WindowId = "SettingsPopup";

        private readonly ISettingsService _settings;
        private readonly IUIService _uiService;

        private GameSettings _baseline;
        private bool _committed;

        public SettingsPresenter(ISettingsService settings, IUIService uiService)
        {
            _settings = settings;
            _uiService = uiService;
        }

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            _committed = false;
            _baseline = _settings.Saved;
            View.Changed += OnChanged;
            View.AcceptClicked += OnAccept;
            View.CancelClicked += OnCancel;
            View.SetValues(_baseline);
            View.SetDirty(false);
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.Changed -= OnChanged;
            View.AcceptClicked -= OnAccept;
            View.CancelClicked -= OnCancel;

            if (!_committed)
            {
                _settings.Cancel();
                View.SetValues(_settings.Saved);
            }

            return base.HideAsync(ct);
        }

        private void OnChanged(GameSettings settings)
        {
            _settings.Apply(settings);
            View.SetDirty(!settings.SameAs(_baseline));
        }

        private void OnAccept()
        {
            _settings.Commit();
            _committed = true;
            _baseline = _settings.Saved;
            View.SetDirty(false);
            Close();
        }

        private void OnCancel() => Close();

        private void Close() => _uiService.ClosePopupAsync(this).Forget();
    }
}