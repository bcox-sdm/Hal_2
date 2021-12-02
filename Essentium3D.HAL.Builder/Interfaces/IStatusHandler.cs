using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    //TODO: JM: Added just to compile, will be removed after removing StatusHandler
    public interface IStatusHandler : IMonitor
    {
        List<IToolHeadStatus> ToolHeadStatusList { get; }
        ICNCStatus CNCStatus { get; }
        ISyncBedStatus SyncBedStatus { get; }
        IMiscStatus MiscStatus { get; }
    }
}

