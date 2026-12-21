using System.Threading;
using Core.Ui;
using Cysharp.Threading.Tasks;

namespace _Content.Scripts.Ui.Popups.Authors
{
    public sealed class AuthorsPresenter : PresenterBase<IAuthorsView>, IPopupPresenter
    {
        public const string WindowId = "AuthorsPopup";

        private readonly IUIService _uiService;

        public AuthorsPresenter(IUIService uiService) => _uiService = uiService;

        public override UniTask ShowAsync(CancellationToken ct = default)
        {
            View.BackClicked += OnBack;
            return base.ShowAsync(ct);
        }

        public override UniTask HideAsync(CancellationToken ct = default)
        {
            View.BackClicked -= OnBack;
            return base.HideAsync(ct);
        }

        private void OnBack() => _uiService.ClosePopupAsync(this).Forget();
    }
}