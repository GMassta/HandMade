using System;
using DG.Tweening;
using UnityEngine;

namespace _Content.Scripts.Gameplay.Visitors
{
    public sealed class VisitorAgent2D : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Transform _gatePoint;
        [SerializeField] private Vector3 _appearOffset = new(-1.2f, 0f, 0f);
        [SerializeField] private Vector3 _exitOffset = new(1.2f, 0f, 0f);
        [SerializeField] private float _appearDuration = 0.6f;
        [SerializeField] private float _leaveDuration = 0.5f;

        private Sequence _sequence;

        public event Action Appeared;
        public event Action Departed;

        public void Appear(CharacterDefinition character)
        {
            Kill();

            gameObject.SetActive(true);
            _renderer.sprite = character.Sprite;
            transform.SetPositionAndRotation(_gatePoint.position + _appearOffset, _gatePoint.rotation);
            SetAlpha(0f);

            _sequence = DOTween.Sequence()
                .Append(transform.DOMove(_gatePoint.position, _appearDuration).SetEase(Ease.OutCubic))
                .Join(_renderer.DOFade(1f, _appearDuration))
                .SetLink(gameObject)
                .OnComplete(() => Appeared?.Invoke());
        }

        public void Leave()
        {
            Kill();

            _sequence = DOTween.Sequence()
                .Append(transform.DOMove(_gatePoint.position + _exitOffset, _leaveDuration).SetEase(Ease.InCubic))
                .Join(_renderer.DOFade(0f, _leaveDuration))
                .SetLink(gameObject)
                .OnComplete(() => Departed?.Invoke());
        }

        public void SetPaused(bool paused)
        {
            if (_sequence == null || !_sequence.IsActive())
                return;

            if (paused)
                _sequence.Pause();
            else
                _sequence.Play();
        }

        private void OnDisable() => Kill();

        private void OnDestroy() => Kill();

        private void Kill()
        {
            if (_sequence == null)
                return;

            _sequence.Kill();
            _sequence = null;
        }

        private void SetAlpha(float value)
        {
            var color = _renderer.color;
            color.a = value;
            _renderer.color = color;
        }
    }
}