using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Bikes
{
    public sealed class BikeZoneHighlighter : MonoBehaviour
    {
        [SerializeField] private Color _validColor = new(0.45f, 0.85f, 0.55f, 0.16f);
        [SerializeField] private Color _hoverColor = new(0.55f, 0.95f, 0.65f, 0.34f);

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private MaterialPropertyBlock _block;
        private IReadOnlyList<BikeZoneVolume> _zones;
        private BikeZoneVolume _hovered;
        private bool _visible;
        
        private void Awake() => _block = new MaterialPropertyBlock();

        public void Show(IReadOnlyList<BikeZoneVolume> zones)
        {
            _zones = zones;
            _visible = true;
            Apply();
        }

        public void SetHovered(BikeZoneVolume volume)
        {
            if (_hovered == volume)
                return;

            _hovered = volume;
            Apply();
        }

        public void Hide()
        {
            _visible = false;
            _hovered = null;
            Apply();
        }

        private void Apply()
        {
            if (_zones == null)
                return;

            foreach (var zone in _zones)
                ApplyVolume(zone, _visible);
        }

        private void ApplyVolume(BikeZoneVolume volume, bool visible)
        {
            if (volume == null || volume.Highlight == null)
                return;

            volume.Highlight.enabled = visible;
            if (!visible)
                return;

            _block.SetColor(BaseColorId, volume == _hovered ? _hoverColor : _validColor);
            volume.Highlight.SetPropertyBlock(_block);
        }
    }
}