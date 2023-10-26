using Common.Config;

namespace MeasurePart.BLTouch.Settings
{
    public class BLTouchSettings : HseSerializableSettings<BLTouchSettings>
    {
        public string ComPort { get; set; } = "COM3";

        /// <summary>
        /// Safe distance before starting touch routine
        /// </summary>
        public double SafeDistance { get; set; } = 3;

        public double PartHeightSensorXOffset { get; set; } = 60.3;      // Measured from tool tip to sensor tip on Maiden.

        public double PartHeightSensorYOffset { get; set; } = -35.0;     // Measured from tool tip to sensor tip on Maiden.

        public double PartHeightSensorZOffset { get; set; } = 0;         // Measured from tool tip to sensor tip on Maiden.

        /// <summary>
        /// Controls the speed for fast search touch routines
        /// </summary>
        public double TouchFastSpeed { get; set; } = 5;

        /// <summary>
        /// Controls speed for low search touch routines
        /// </summary>
        public double TouchSlowSpeed { get; set; } = 1;
    }
}