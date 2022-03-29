namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSettings240 : CalibrationSettings1
    {
        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public override double MinZ { get; set; } = -1.0;

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        public override double SafeDistance { get; set; } = 10;
    }
}