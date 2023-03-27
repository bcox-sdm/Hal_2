using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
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
        /// Start the status monitoring
        /// </summary>
        void StartStatusMonitor();

        /// <summary>
        /// Stops the status monitoring
        /// </summary>
        void StopStatusMonitor();
    }
}

