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
    public interface IBedCalibration: ICalibrate
    {
        /// <summary>
        /// Starts Bed Mapping Routine in grid based on config file. DEPRECATED
        /// </summary>
        void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);


        /// <summary>
        /// Starts the rough touch Routine
        /// </summary>
        void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);  // Not currently in any HMI for this branch but is in the 240


    }
}
