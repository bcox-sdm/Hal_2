using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IStatusHandler
    {
        int RefreshCycle { get; set; }

        /// <summary>
        /// invoked in a separate Task
        /// </summary>
        Action OnCycleEnded { get; set; }

        void Start();

        void Stop();

        List<IToolHeadStatus> ToolHeadStatusList { get; }

        ICNCStatus CNCStatus { get; }
        IBedStatus BedStatus { get; }
        IMiscStatus MiscStatus { get; }
        
    }
}

