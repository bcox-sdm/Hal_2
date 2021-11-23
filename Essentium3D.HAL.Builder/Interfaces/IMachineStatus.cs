using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <summary>
    /// Represents the state schema of the machine. <seealso cref="IHSE280_StatusHandler"/>.
    /// </summary>
    /// <remarks>JJF -- Remove product-specific peripherals.</remarks>
    public interface IMachineStatus
    {
        List<IToolHeadStatus> ToolHeadStatusList { get; }
        ICNCStatus CNCStatus { get; }
    }
}

