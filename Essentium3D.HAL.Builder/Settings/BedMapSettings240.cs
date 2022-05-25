using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class BedMapSettings240 : BedMapSettingsBase<BedMapSettings240>
    {
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        public override double MappingGridStartY { get; set; } = 35;

        /// <summary>
        /// Z Position for starting each touch routine on each point of the grid
        /// </summary>
        public override double MappingGridStartZ { get; set; } = 2;

        /// <summary>
        /// Delta X distance to generate sampling grid [User units].
        /// </summary>
        public override double IncrementX { get; set; } = 60;

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        public override double IncrementY { get; set; } = 75;

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        public override int[] GridNxM { get; set; } = new int[] { 7, 5 };

        /// <summary>
        /// Safe distance before starting Mapping routines
        /// </summary>
        public override double SafeDistance { get; set; } = 3;
    }
}
