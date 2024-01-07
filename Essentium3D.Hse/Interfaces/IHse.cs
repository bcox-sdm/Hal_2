// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Features;

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHse : IProduct, ICnc, IEventHandling, IMachineCalibration
    {
        bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);
        List<int> GetInvolvedToolheadsOnGcode(string gcode);


        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        double XYDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        double ZDistance { get; set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        double EDistance { get; set; }
        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        double XYSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        double ZSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        double ESpeed { get; set; }

    }
}
