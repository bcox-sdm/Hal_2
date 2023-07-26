using Essentium3D.Hse.Settings;

namespace Essentium3D.DeD.Settings
{
    public class CalibrationSettings : CalibrationSettingsBase<CalibrationSettings>
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public override double MinZ { get; set; } = -5.0;

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        public override double SafeDistance { get; set; } = 20;

        public double TouchSensorXOffset { get; set; } = 47.79;     // Measured from tool tip to sensor tip on Maiden.
        public double TouchSensorYOffset { get; set; } = -76.30;    // Measured from tool tip to sensor tip on Maiden.
        public double TouchSensorZOffset { get; set; } = 1;         // Measured from tool tip to sensor tip on Maiden.

    }
}