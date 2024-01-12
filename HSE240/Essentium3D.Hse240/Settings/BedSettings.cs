using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.Hse240.Settings
{
    public class BedSettings : BedSettingsBase<BedSettings>
    {
        /// <summary>
        /// Relative distance measured from Home Position to help set MaxLimit
        /// </summary>
        public override double MaxLimOffset { get; set; } = 2;

        /// <summary>
        /// X, Y, Z Position for Rough touch Initial Search
        /// </summary>
        public override double[] RoughTouchPosition { get; set; } = new double[] { 265, 190, 15 };

        /// <summary>
        /// Bed Safe distance before starting bed routines (Not include Bed Mapping and ABL)
        /// </summary>
        public override double SafeDistance { get; set; } = 3;

        /// <summary>
        /// X, Y, Position of front left support post on 240 Bed.
        /// </summary>
        public virtual double[] BedSupportLeft { get; set; } = new double[] { 122, 56 };

        /// <summary>
        /// X, Y, Position of front back center post on 240 Bed.
        /// </summary>
        public virtual double[] BedSupportCenter { get; set; } = new double[] { 280, 300 };

        /// <summary>
        /// X, Y, Position of front right support post on 240 Bed.
        /// </summary>
        public virtual double[] BedSupportRight { get; set; } = new double[] { 435, 56 };

        /// <summary>
        /// Pitch of the screw used in the 240 bed supports for adjustment. Units [mm].
        /// </summary>
        public virtual double AdjustmentScrewPitch { get; set; } = 0.8;

        /// <summary>
        /// The acceptable tolerance that the 240 bed can be, in terms of planarity. Units [mm].
        /// </summary>
        public virtual double BedLevelTolerance { get; set; } = 0.1;
        public override double HomePositionNominal { get; set; } =  374;
        public override double HomePositionTolerance { get; set; } = 8;
    }
}
