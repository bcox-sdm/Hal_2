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
    /// General Calibration interface, implement in all calibrations 
    /// </summary>
    public interface ICalibrate
    {

        /// <summary>
        /// Aborts ABL and Offset Calibration Routines
        /// </summary>
        void AbortCalibrationRoutine();
    }
}
