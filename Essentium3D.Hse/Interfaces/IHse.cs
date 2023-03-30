// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHse : IProduct, IEventHandling, IMachineCalibration
    {
        /// <summary>
        /// Is the printer paused during a print
        /// </summary>
        bool IsPrintPaused { get; set; }
        /// <summary>
        /// Start Logging Data
        /// </summary>
        void StartDataLogging();
        /// <summary>
        /// Stop Logging Data
        /// </summary>
        void StopDataLogging();
        /// <summary>
        /// Open Loggind Data File
        /// </summary>
        void OpenLatestDataLog();
       

    }
}
