using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System.Threading;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Domain;
using MathNet.Numerics.LinearAlgebra;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IToolheadCalibration
    {
        /// <summary>
        /// Contains the Calibration parameters
        /// </summary>
        CalibrationParametersType CalibrationParameters { get; set; }
        /// <summary>
        /// Initialize Touch Routine
        /// </summary>
        /// <param name="mre"></param>
        void StartTouchRoutine(int toolHead = -1);
        /// <summary>
        /// Initialize Touch Routine for calibration sensor
        /// </summary>
        /// <param name="mre"></param>
        void StartCalibrationTouchRoutine();
        /// <summary>
        /// Returns the last sample value from the active toolhead
        /// </summary>
        /// <returns></returns>
        double GetTouchSample(int toolHead = -1);
        /// <summary>
        /// Returns the last sample value from the calibration sensor
        /// </summary>
        /// <returns></returns>
        double GetCalibrationTouchSample();
        /// <summary>
        /// Returns the source of the last calibration probe (t0abl, t1abl, cal button, etc.)
        /// </summary>
        /// <returns>Enum type of which probe was touched</returns>
        TriggerSourceType GetCalibrationTouchSource();
        /// <summary>
        /// Auto-calibrate both heads.
        /// Long blocking method, use a task and monitor progress
        /// </summary>
        /// <returns></returns>
        (double, double, double) OffsetsAutoCalibrationRoutine();  // TODO: Move to HSE240 and HSE280 individually.
        /// <summary>
        /// Returns true if the touch routine is active
        /// </summary>
        bool IsTouchActive { get; }
    }
}
