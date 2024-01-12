using Essentium3D.Hse.Settings.Features;

namespace Essentium3D.Hse280.Settings
{
    public class BedMapSettings : BedMapSettingsBase<BedMapSettings>
    {
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        public override double MappingGridStartY { get; set; } = 30;

        /// <summary>
        /// Delta X distance to generate sampling grid [User units].
        /// </summary>
        public override double IncrementX { get; set; } = 70;

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        public override double IncrementY { get; set; } = 90;

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        public override int[] GridNxM { get; set; } = new int[] { 9, 6 };

        /// <summary>
        /// Default XY Speed for Mapping Routines
        /// </summary>
        public override double RoutineXYSpeed { get; set; } = 700;

        /// <summary>
        /// Default Z Speed for Mapping Routines
        /// </summary>
        public override double RoutineZSpeed { get; set; } = 30;
    }
}
