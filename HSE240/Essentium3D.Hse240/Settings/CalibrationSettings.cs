using Essentium3D.Hse.Settings.Features;

namespace Essentium3D.Hse240.Settings
{
    public class CalibrationSettings : CalibrationSettingsBase<CalibrationSettings>
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public override double MinZ { get; set; } = -1.0;

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        public override double SafeDistance { get; set; } = 10;

        /// <summary>
        /// Height of Calibration Button 
        /// </summary>
        public override double ButtonHeight { get; set; } = 0.6;
    }
}