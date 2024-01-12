using System;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IMonitor
    {
        /// <summary>
        /// Used to establish the period of the monitoring task
        /// </summary>
        int RefreshTime { get; set; }

        /// <summary>
        /// invoked in a separate Task
        /// </summary>
        event Action OnCycleEnded;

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
