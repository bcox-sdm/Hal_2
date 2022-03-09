namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedMappingParameterDefaults : HseSerializableSettings
    {
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        public virtual double MappingGridStartY { get; set; } = 30;

        /// <summary>
        /// Z Position for starting each touch routine on each point of the grid
        /// </summary>
        public virtual double MappingGridStartZ { get; set; } = 3;

        /// <summary>
        /// Delta X distance to generate sampling grid [User units]
        /// </summary>
        public virtual double IncrementX { get; set; } = 70;

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        public virtual double IncrementY { get; set; } = 90;

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        public virtual int[] GridNxM { get; set; } = new int[] { 9, 6 };

        /// <summary>
        /// Sets the Bed position where Topo is completly dissipated
        /// </summary>
        public virtual double ZTopoDisipationPosition { get; set; } = 10;

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get; set; } = -4;

        /// <summary>
        /// Sets the Index on the ErrorMap Agito array for selected Toolhead
        /// </summary>
        public virtual int[] ErrMapStartIndexes { get; set; } = new int[] { 1, 1000 };

        /// <summary>
        /// Safe distance before starting Mapping routines
        /// </summary>
        public virtual double SafeDistance { get; set; } = 25;

        /// <summary>
        /// Default XY Speed for Mapping Routines
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; } = 700;

        /// <summary>
        /// Default Z Speed for Mapping Routines
        /// </summary>
        public virtual double RoutineZSpeed { get; set; } = 30;

        /// <summary>
        /// Legacy support
        /// </summary>
        public BedMappingParametersType Convert()
        {
            return new BedMappingParametersType()
            {
                ZTopoDisipationPosition = ZTopoDisipationPosition,
                ErrMapStartIndexes = ErrMapStartIndexes,
                MappingGridStartY = MappingGridStartY,
                MappingGridStartZ = MappingGridStartZ,
                RoutineXYSpeed = RoutineXYSpeed,
                RoutineZSpeed = RoutineZSpeed,
                SafeDistance = SafeDistance,
                IncrementX = IncrementX,
                IncrementY = IncrementY,
                GridNxM = GridNxM,
                MinZ = MinZ,
            };
        }
    }
}