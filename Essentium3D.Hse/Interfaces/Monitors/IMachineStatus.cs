using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.Cnc;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    /// <summary>
    /// Represents the state schema of the machine. <seealso cref="IHSE280_StatusMonitor"/>.
    /// </summary>
    /// <remarks>JJF -- Remove product-specific peripherals.</remarks>
    public interface IMachineStatus
    {
        List<IToolStatus> ToolHeadStatusList { get; }
        ICncStatus CNCStatus { get; }


        /// <summary>
        /// Stops the status monitoring
        /// </summary>
        void StopStatusMonitor();
    }
}

