using System;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Flow
{
    public sealed class GameOverTestTrigger : IStartable, IDisposable
    {
        private readonly IGameFlowService _flow;
        private readonly InputAction _finishAction;

        public GameOverTestTrigger(IGameFlowService flow)
        {
            _flow = flow;
            _finishAction = new InputAction("FinishGame", InputActionType.Button, "<Keyboard>/space");
        }

        public void Start()
        {
            _finishAction.performed += OnFinish;
            _finishAction.Enable();
        }

        public void Dispose()
        {
            _finishAction.performed -= OnFinish;
            _finishAction.Disable();
            _finishAction.Dispose();
        }

        private void OnFinish(InputAction.CallbackContext _) => _flow.Finish();
    }
}