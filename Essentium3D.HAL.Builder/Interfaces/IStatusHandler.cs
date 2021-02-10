using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IStatusHandler : IMonitor
    {
 

        List<IToolHeadStatus> ToolHeadStatusList { get; }

        ICNCStatus CNCStatus { get; }
        IBedStatus BedStatus { get; }
        IMiscStatus MiscStatus { get; }
    }
}

