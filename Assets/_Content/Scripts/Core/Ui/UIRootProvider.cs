using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Ui
{
    public class UIRootProvider : MonoBehaviour, IUIRootProvider
    {
        [SerializeField] private UIDocument uiDocument;

        private IReadOnlyDictionary<UILayer, VisualElement> _layers;

        public IReadOnlyDictionary<UILayer, VisualElement> Layers => _layers ??= BuildLayers();
        public UIDocument UIDocument => uiDocument;

        private Dictionary<UILayer, VisualElement> BuildLayers()
        {
            var root = uiDocument.rootVisualElement;
            root.style.width = Length.Percent(100);
            root.style.height = Length.Percent(100);
            root.style.flexGrow = 1;

            return new Dictionary<UILayer, VisualElement>
            {
                [UILayer.Main] = CreateLayer(root, "main-layer"),
                [UILayer.Popup] = CreateLayer(root, "popup-layer"),
                [UILayer.Loading] = CreateLayer(root, "loading-layer"),
            };
        }

        private static VisualElement CreateLayer(VisualElement root, string name)
        {
            var layer = new VisualElement { name = name };
            layer.style.position = Position.Absolute;
            layer.style.left = 0; layer.style.right = 0; layer.style.top = 0; layer.style.bottom = 0;
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);
            return layer;
        }
    }
}