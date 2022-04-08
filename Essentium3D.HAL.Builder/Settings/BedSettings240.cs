namespace Essentium3D.HAL.Builder.Settings
{
    public class BedSettings240 : BedSettingsBase<BedSettings240>
    {
        /// <summary>
        /// Relative distance measured from Home Position to help set MaxLimit
        /// </summary>
        public override double MaxLimOffset { get; set; } = 25;

        /// <summary>
        /// X, Y, Z Position for Rough touch Initial Search
        /// </summary>
        public override double[] RoughTouchPosition { get; set; } = new double[] { 280, 180, 15 };

        /// <summary>
        /// Bed Safe distance before starting bed routines (Not include Bed Mapping and ABL)
        /// </summary>
        public override double SafeDistance { get; set; } = 3;
    }
}
