using _Content.Scripts.Gameplay.Bikes;
using _Content.Scripts.Gameplay.Dialogue;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.GameZones;
using _Content.Scripts.Gameplay.Orders;
using _Content.Scripts.Gameplay.Save;
using _Content.Scripts.Gameplay.Settings;
using _Content.Scripts.Gameplay.Visitors;
using _Content.Scripts.Ui.Dialogue;
using _Content.Scripts.Ui.Game;
using _Content.Scripts.Ui.Popups.EndGame;
using _Content.Scripts.Ui.Popups.Pause;
using _Content.Scripts.Ui.RepairMode;
using _Content.Scripts.Ui.Settings;
using _Content.Scripts.Ui.ZoneNavigation;
using Core.Ui;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Scenes
{
    public class GameSceneLifetimeScope : SceneLifetimeScope
    {
        private const string GameWindowKey = "Ui/windows/GameWindow";
        private const string PauseMenuKey = "Ui/popups/PauseMenu";
        private const string EndGamePopupKey = "Ui/popups/GameEndPopup";
        private const string SettingsPopupKey = "Ui/popups/SettingsPopup";
        private const string DialoguePopupKey = "Ui/popups/DialoguePopup";
        private const string RepairModePopupKey = "Ui/popups/RepairModePopup";
        private const string ZoneNavigationPopupKey = "Ui/popups/ZoneNavigationPopup";
        
        [SerializeField] private ZoneCameraRig _zoneCameraRig;
        [SerializeField] private StoragePoseRig _storageRig;
        [SerializeField] private ZoneDragRig _workbenchRig;

        [SerializeField] private VisitorStageRig _visitorRig;
        [SerializeField] private BikeZoneRig _bikeRig;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_zoneCameraRig);
            builder.Register<ZoneCameraService>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.Register<ZoneSettleService>(Lifetime.Scoped).As<IZoneSettleService>();
            builder.Register<ZoneLockService>(Lifetime.Scoped).As<IZoneLockService>();
            
            builder.RegisterEntryPoint<ZoneInputHandler>();
            builder.RegisterEntryPoint<ZoneDragInputHandler>();
            builder.RegisterEntryPoint<StorageEdgeInputHandler>();
            builder.RegisterEntryPoint<WorkbenchZoomInputHandler>();

            builder.RegisterComponent(_storageRig);
            builder.RegisterComponent(_workbenchRig);
            builder.Register<DragCursorService>(Lifetime.Scoped).AsImplementedInterfaces();
            builder.Register<UiPointerFilter>(Lifetime.Scoped).AsImplementedInterfaces();


            builder.RegisterPopup<ZoneNavigationPresenter, ZoneNavigationView>(ZoneNavigationPresenter.WindowId, ZoneNavigationPopupKey);
            builder.RegisterEntryPoint<ZoneNavigationController>();
            
            builder.Register<DialogueService>(Lifetime.Scoped).As<IDialogueService>();
            builder.RegisterPopup<DialoguePresenter, DialogueView>(DialoguePresenter.WindowId, DialoguePopupKey);
            builder.RegisterEntryPoint<DialogueController>();
            
            builder.RegisterComponent(_visitorRig);
            builder.RegisterComponent(_bikeRig);

            builder.Register<CharacterSelector>(Lifetime.Scoped).As<ICharacterSelector>();
            builder.Register<OrderService>(Lifetime.Scoped).As<IOrderService>();
            builder.Register<VisitorQueue>(Lifetime.Scoped).As<IVisitorQueue>();
            builder.RegisterEntryPoint<VisitorDirector>();

            builder.Register<BikePlacementService>(Lifetime.Scoped).As<IBikePlacementService>();
            builder.Register<WorldInteractionGate>(Lifetime.Scoped).As<IWorldInteractionGate>();
            builder.Register<WorldInteractionLock>(Lifetime.Scoped).As<IWorldInteractionLock>();
            builder.Register<PointerPlaneProjector>(Lifetime.Scoped).As<IPointerPlaneProjector>();
            builder.Register<PointerDragState>(Lifetime.Scoped).As<IPointerDragState>();
            builder.Register<BikeRegistry>(Lifetime.Scoped).As<IBikeRegistry>();
            builder.Register<BikeGhostView>(Lifetime.Scoped);

            builder.RegisterPopup<RepairModePresenter, RepairModeView>(RepairModePresenter.WindowId, RepairModePopupKey);
            builder.RegisterEntryPoint<WorkbenchCameraModeService>().As<IWorkbenchCameraModeService>();
            builder.RegisterEntryPoint<WorkbenchInspectClickHandler>();
            builder.RegisterEntryPoint<RepairModeController>();
            builder.RegisterEntryPoint<BikeDragController>();
            builder.RegisterEntryPoint<BikeSpawner>();

            builder.RegisterWindow<GameWindowPresenter, GameWindowView>(GameWindowPresenter.WindowId, GameWindowKey);
            builder.RegisterPopup<SettingsPresenter, SettingsView>(SettingsPresenter.WindowId, SettingsPopupKey);
            builder.RegisterPopup<PauseMenuPresenter, PauseMenuView>(PauseMenuPresenter.WindowId, PauseMenuKey);
            builder.RegisterPopup<EndGamePresenter, EndGameView>(EndGamePresenter.WindowId, EndGamePopupKey);
            
            builder.Register<GameSaveOnExit>(Lifetime.Scoped);
            builder.RegisterBuildCallback(resolver => resolver.Resolve<GameSaveOnExit>());

            builder.Register<GameFlowService>(Lifetime.Scoped).As<IGameFlowService>();
            builder.Register<GameplayInputArbiter>(Lifetime.Scoped).As<IGameplayInputArbiter>();

            builder.RegisterEntryPoint<PauseController>();
            builder.RegisterEntryPoint<GameplayInputGate>();
            builder.RegisterEntryPoint<EndGameController>();
            builder.RegisterEntryPoint<GameOverTestTrigger>();
            builder.RegisterEntryPoint<SceneSettingsInitializer>();
        }
    }
}