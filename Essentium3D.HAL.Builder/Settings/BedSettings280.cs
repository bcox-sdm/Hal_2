namespace Essentium3D.HAL.Builder.Settings
{
    public class BedSettings280 : BedSettingsBase<BedSettings280>
    {
        /// <summary>
        /// Bed Home Position
        /// </summary>
        public override double HomePosition { get; set; } = 600;

        /// <summary>
        /// Maximum allowed position for Bed
        /// </summary>
        public override double MaxLimit { get; set; } = 620;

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
