using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IMonitor
    {
        /// <summary>
        /// Used to establish the period of the monitoring task
        /// </summary>
        int RefreshCycle { get; set; }

        /// <summary>
        /// invoked in a separate Task
        /// </summary>
        Action OnCycleEnded { get; set; }

        /// <summary>
        /// Starts Monitoring
        /// </summary>
        void Start();

        /// <summary>
        /// Stops Monitoring
        /// </summary>
        void Stop();
    }
}
