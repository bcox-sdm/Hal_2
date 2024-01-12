using Essentium3D.Hse.Settings.Features;

namespace Essentium3D.Hse280.Settings
{
    public class CalibrationSettings : CalibrationSettingsBase<CalibrationSettings>
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public override double MinZ { get; set; } = 1.5;

        /// <summary>
        /// Default XY Speed for Calibration routine
        /// </summary>
        public override double RoutineXYSpeed { get; set; } = 700;

        /// <summary>
        /// Default Z Speed for Calibration routine
        /// </summary>
        public override double RoutineZSpeed { get; set; } = 30;
    }
}