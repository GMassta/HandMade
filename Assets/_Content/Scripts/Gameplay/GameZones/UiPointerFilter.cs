using Core.Ui;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace _Content.Scripts.Gameplay.GameZones
{
    public sealed class UiPointerFilter : IUiPointerFilter
    {
        private readonly IUIRootProvider _ui;

        public UiPointerFilter(IUIRootProvider ui) => _ui = ui;

        public bool IsOverUi()
        {
            var mouse = Mouse.current;
            var document = _ui.UIDocument;
            if (mouse == null || document == null || document.rootVisualElement == null)
                return false;

            var panel = document.rootVisualElement.panel;
            if (panel == null)
                return false;

            var position = RuntimePanelUtils.ScreenToPanel(panel, mouse.position.ReadValue());
            var picked = panel.Pick(position);
            while (picked != null)
            {
                if (picked is Button)
                    return true;
                picked = picked.parent;
            }

            return false;
        }
    }
}