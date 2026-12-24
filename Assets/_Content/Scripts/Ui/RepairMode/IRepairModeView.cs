using System;
using Core.Ui;

namespace _Content.Scripts.Ui.RepairMode
{
    public interface IRepairModeView : IView
    {
        event Action ExitRequested;
    }
}