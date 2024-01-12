using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.Hse280.Settings
{
    public class BedSettings : BedSettingsBase<BedSettings>
    {
        /// <summary>
        /// Relative distance measured from Home Position to help set MaxLimit
        /// </summary>
        public override double MaxLimOffset { get; set; } = 25;

        /// <summary>
        /// X, Y, Z Position for Rough touch Initial Search
        /// </summary>
        public override double[] RoughTouchPosition { get; set; } = new double[] { 400, 250, 25 };

        /// <summary>
        /// Default XY Speed for Bed Routines
        /// </summary>
        public override double RoutineXYSpeed { get; set; } = 700;
        public override double HomePositionNominal { get; set; } = 600;
        public override double HomePositionTolerance { get; set; } = 4.5;
    }
}
