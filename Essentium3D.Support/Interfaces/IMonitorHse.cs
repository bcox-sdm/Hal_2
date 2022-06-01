using System;

namespace Essentium3D.Support.Interfaces
{
    public interface IMonitorHse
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
