using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces.Features
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMachineCalibration
    {
        void CalibrateAxesMaxLimit();
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// </summary>
        void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        /// <summary>
        /// Aborts ABL and Offset Calibration Routines
        /// </summary>
        void AbortCalibrationRoutine();

        /// <summary>
        /// Starts the rough touch Routine
        /// </summary>
        void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);  // Not currently in any HMI for this branch but is in the 240

        /// <summary>
        /// Enables or disables topo
        /// </summary>
        TopoState TopoEnable { get; set; }
        /// <summary>
        /// Read/Writes regitister for user Z offset, such as thicker/thinner. 
        /// </summary>
        double DynamicZOffset { get; set; }
        /// <summary>
        /// Set the topo disipation distance.
        /// </summary>
        double TopoDisipationDistance { get; set; }
    }
}
