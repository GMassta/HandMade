using System;
using Core.Ui;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.RepairMode
{
    public sealed class RepairModeView : ViewBase, IRepairModeView
    {
        private Button _exit;

        public event Action ExitRequested;

        protected override void OnVisualAttached()
        {
            _exit = Root.Q<Button>("exit-button");
            _exit.clicked += () => ExitRequested?.Invoke();
        }
    }
}