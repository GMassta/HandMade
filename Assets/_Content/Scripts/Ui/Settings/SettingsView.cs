using System;
using System.Collections.Generic;
using System.Threading;
using _Content.Scripts.Gameplay.Settings;
using Core.Ui;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.Settings
{
    public sealed class SettingsView : ViewBase, ISettingsView
    {
        private const string RootHiddenClass = "settings--hidden";
        private const string CardHiddenClass = "settings__card--hidden";
        private const string ActiveSegmentClass = "settings__segment--active";
        private const string DirtyClass = "settings__accept--dirty";
        private const int ShowDurationMs = 320;
        private const int HideDurationMs = 220;

        private readonly Dictionary<Button, AntiAliasingMode> _segments = new();

        private VisualElement _root;
        private VisualElement _card;
        private Slider _music;
        private Slider _sfx;
        private Label _musicValue;
        private Label _sfxValue;
        private Toggle _postEffects;
        private Button _accept;
        private AntiAliasingMode _antiAliasing;
        private GameSettings _values;
        private bool _ready;

        public event Action<GameSettings> Changed;
        public event Action AcceptClicked;
        public event Action CancelClicked;

        protected override void OnVisualAttached()
        {
            _root = Root.Q<VisualElement>("settings");
            _card = Root.Q<VisualElement>("card");
            _music = Root.Q<Slider>("music-volume");
            _sfx = Root.Q<Slider>("sfx-volume");
            _musicValue = Root.Q<Label>("music-value");
            _sfxValue = Root.Q<Label>("sfx-value");
            _postEffects = Root.Q<Toggle>("post-effects");
            _accept = Root.Q<Button>("btn-accept");

            BindSegment("aa-off", AntiAliasingMode.Off);
            BindSegment("aa-x2", AntiAliasingMode.X2);
            BindSegment("aa-x4", AntiAliasingMode.X4);
            BindSegment("aa-x8", AntiAliasingMode.X8);

            _music.RegisterValueChangedCallback(OnSliderChanged);
            _sfx.RegisterValueChangedCallback(OnSliderChanged);
            _postEffects.RegisterValueChangedCallback(OnToggleChanged);

            _accept.clicked += () => AcceptClicked?.Invoke();
            Root.Q<Button>("btn-exit").clicked += () => CancelClicked?.Invoke();
        }

        public void SetValues(GameSettings settings)
        {
            _values = settings.Clone();
            _music.SetValueWithoutNotify(_values.MusicVolume);
            _sfx.SetValueWithoutNotify(_values.SfxVolume);
            _postEffects.SetValueWithoutNotify(_values.PostEffects);
            _antiAliasing = _values.AntiAliasing;
            RefreshSegments();
            RefreshValues();
        }

        public void SetDirty(bool dirty)
        {
            if (dirty)
                _accept.AddToClassList(DirtyClass);
            else
                _accept.RemoveFromClassList(DirtyClass);
        }

        public override async UniTask PlayShowAnimation(CancellationToken ct = default)
        {
            _ready = false;
            Root.style.display = DisplayStyle.Flex;
            _root.AddToClassList(RootHiddenClass);
            _card.AddToClassList(CardHiddenClass);

            await UniTask.NextFrame(ct);

            if (_values != null)
                SetValues(_values);

            _ready = true;

            _root.RemoveFromClassList(RootHiddenClass);
            _card.RemoveFromClassList(CardHiddenClass);

            await UniTask.Delay(ShowDurationMs, DelayType.UnscaledDeltaTime, cancellationToken: ct);
        }

        public override async UniTask PlayHideAnimation(CancellationToken ct = default)
        {
            _ready = false;
            _root.AddToClassList(RootHiddenClass);
            _card.AddToClassList(CardHiddenClass);

            await UniTask.Delay(HideDurationMs, DelayType.UnscaledDeltaTime, cancellationToken: ct);

            Root.style.display = DisplayStyle.None;
        }

        private void BindSegment(string name, AntiAliasingMode mode)
        {
            var button = Root.Q<Button>(name);
            _segments.Add(button, mode);
            button.clicked += () => OnSegmentClicked(mode);
        }

        private void OnSegmentClicked(AntiAliasingMode mode)
        {
            if (!_ready || _antiAliasing == mode)
                return;

            _antiAliasing = mode;
            RefreshSegments();
            Publish();
        }

        private void OnSliderChanged(ChangeEvent<float> evt)
        {
            if (!_ready)
                return;

            RefreshValues();
            Publish();
        }

        private void OnToggleChanged(ChangeEvent<bool> evt)
        {
            if (!_ready)
                return;

            Publish();
        }
        
        private void Publish()
        {
            var settings = BuildSettings();

            if (settings.SameAs(_values))
                return;

            _values = settings;
            Changed?.Invoke(settings);
        }

        private void RefreshSegments()
        {
            foreach (var pair in _segments)
            {
                if (pair.Value == _antiAliasing)
                    pair.Key.AddToClassList(ActiveSegmentClass);
                else
                    pair.Key.RemoveFromClassList(ActiveSegmentClass);
            }
        }

        private void RefreshValues()
        {
            _musicValue.text = $"{Mathf.RoundToInt(_music.value * 100f)}%";
            _sfxValue.text = $"{Mathf.RoundToInt(_sfx.value * 100f)}%";
        }

        private GameSettings BuildSettings() => new()
        {
            MusicVolume = _music.value,
            SfxVolume = _sfx.value,
            AntiAliasing = _antiAliasing,
            PostEffects = _postEffects.value
        };
    }
}