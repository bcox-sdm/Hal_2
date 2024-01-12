using Common;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using System.Threading;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces.Features
{
    public interface IToolheadCalibration : ICalibrate
    {
        /// <summary>
        /// Contains the Calibration parameters
        /// </summary>
        // CalibrationSettingsBase CalibrationParameters { get; set; } // JJF -- This is product specific. 

        /// <summary>
        /// Initialize Touch Routine or Calibration routine
        /// </summary>
        /// <param name="mre"></param>
        TouchRoutineResult StartTouchRoutine(CancellationToken canToken, int toolHead = -1, bool isCalibration = false);

        /// <summary>
        /// Returns the last sample value from the active toolhead
        /// </summary>
        /// <returns></returns>
        double GetTouchSample(int toolHead = -1);
        /// <summary>
        /// Returns the last sample value from the calibration sensor
        /// </summary>
        /// <returns></returns>
        double GetCalibrationTouchSample(int toolHead = -1, bool isCalibration = false);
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
        (double, double, double) OffsetsAutoCalibrationRoutine(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);  // TODO: Move to HSE240 and HSE280 individually.

        public void SaveOffsets((double, double, double) offsets);

        public void ReloadOffsets();

        /// <summary>
        /// Returns true if the touch routine is active
        /// </summary>
        bool IsTouchActive { get; }


        /// <summary>
        /// Returns true if the calibration sensor touch routine is active
        /// </summary>
        bool IsCalibrationTouchActive { get; }
    }
}
