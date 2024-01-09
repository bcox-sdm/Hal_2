using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.Cnc;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    /// <summary>
    /// Implement basic structure to perform status monitoring
    /// </summary>
    public interface IMachineStatus
    {
        /// <summary>
        /// Starts the status monitoring
        /// </summary>
        void StartStatusMonitor();

        /// <summary>
        /// Stops the status monitoring
        /// </summary>
        void StopStatusMonitor();

    }
}

