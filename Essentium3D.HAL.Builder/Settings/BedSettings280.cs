using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse280.Settings
{
    public class BedSettings280 : BedSettingsBase<BedSettings280>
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
    }
}
