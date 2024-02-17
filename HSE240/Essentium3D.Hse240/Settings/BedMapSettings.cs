using Essentium3D.Hse.Settings.Features;

namespace Essentium3D.Hse240.Settings
{
    public class BedMapSettings : BedMapSettingsBase<BedMapSettings>
    {
        /// <summary>
        /// X Position Reference for Bed Map Grid
        /// </summary>
        public double MappingGridStartX { get; set; } = -0.5;
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        public override double MappingGridStartY { get; set; } = -0.5;

        /// <summary>
        /// Z Position for starting each touch routine on each point of the grid
        /// </summary>
        public override double MappingGridStartZ { get; set; } = 2;

        /// <summary>
        /// Delta X distance to generate sampling grid [User units].
        /// </summary>
        public override double IncrementX { get; set; } = 59;

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        public override double IncrementY { get; set; } = 23;

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        public override int[] GridNxM { get; set; } = new int[] { 8, 15 };

        /// <summary>
        /// Safe distance before starting Mapping routines
        /// </summary>
        public override double SafeDistance { get; set; } = 3;
    }
}
