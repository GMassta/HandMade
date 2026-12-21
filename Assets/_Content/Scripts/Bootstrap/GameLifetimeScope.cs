using System;
using _Content.Scripts.Bootstrap;
using _Content.Scripts.Gameplay.Save;
using _Content.Scripts.Gameplay.Settings;
using Core._Content.Scripts.Core.Loading;
using Core.Bootstrap;
using Core.ResourcesService;
using Core.Scenes;
using Core.Scenes.SceneTranslation;
using Core.Ui;
using Core.Windows;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private CoreSettings coreSettings;

    protected override void Configure(IContainerBuilder builder)
    {
        if (coreSettings == null)
            throw new InvalidOperationException($"{nameof(GameLifetimeScope)}: не назначен CoreSettings");

        builder.RegisterInstance(coreSettings);
        builder.RegisterInstance(coreSettings.SceneCatalog);

        builder.RegisterMessagePipe();

        builder.Register<ResourceService>(Lifetime.Singleton).As<IResourceService>();
        builder.Register<WindowRegistry>(Lifetime.Singleton).As<IWindowRegistry>();
        builder.Register<WindowFactory>(Lifetime.Singleton).As<IWindowFactory>();
        builder.Register<UiService>(Lifetime.Singleton).As<IUIService>();
        builder.Register<SceneLoadingService>(Lifetime.Singleton).As<ISceneLoadingService>();
        builder.Register<LoadingProgress>(Lifetime.Singleton).As<ILoadingProgress>();
        builder.Register<SceneInitialization>(Lifetime.Singleton).As<ISceneInitialization>();
        builder.Register<TransitionArgs>(Lifetime.Singleton).As<ITransitionArgs>();
        builder.Register<SceneTransitionService>(Lifetime.Singleton).As<ISceneTransitionService>();
        
        builder.Register<PlayerPrefsSettingsStorage>(Lifetime.Singleton).As<ISettingsStorage>();
        builder.Register<AudioSettingsApplier>(Lifetime.Singleton).As<ISettingsApplier>();
        builder.Register<RenderSettingsApplier>(Lifetime.Singleton).As<ISettingsApplier>();
        builder.Register<SettingsService>(Lifetime.Singleton).As<ISettingsService>();
        
        builder.Register<BinarySaveSerializer>(Lifetime.Singleton).As<ISaveSerializer>();
        builder.Register<SaveService>(Lifetime.Singleton).As<ISaveService>();

        builder.RegisterComponentInHierarchy<UIRootProvider>().As<IUIRootProvider>();

        builder.RegisterWindow<LoadingPresenter, LoadingView>(CoreWindowIds.Loading, coreSettings.LoadingWindowKey);

        builder.Register<GameController>(Lifetime.Singleton);
        builder.RegisterEntryPoint<GameEntryPoint>();
        builder.RegisterEntryPoint<BootstrapEntryPoint>();
    }
}
