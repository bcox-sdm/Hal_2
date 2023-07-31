// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHse : IProduct, IEventHandling, IMachineCalibration
    {
        #region Logging Data
        /// <summary>
        /// Start Logging Data
        /// </summary>
        void StartDataLogging();
        /// <summary>
        /// Stop Logging Data
        /// </summary>
        void StopDataLogging();

        #endregion Logging Data

        bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);
        List<int> GetInvolvedToolheadsOnGcode(string gcode);

        #region CNC
        ON_OFF StepMode { get; set; }
        int FeedrateOverride { get; set; }
        /// <summary>
        /// Is the printer paused during a print
        /// </summary>
        bool IsPaused { get; set; }
        #endregion CNC




    }
}
