using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Interfaces;

using System;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BedMapSettingsBase : HseSerializableSettings<BedMapSettingsBase>
    {
        /// <summary>
        /// Y Position reference for Bed Map Grid
        /// </summary>
        public virtual double MappingGridStartY { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Delta X distance to generate sampling grid [User units].
        /// </summary>
        public virtual double IncrementX { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Delta Y distance to generate sampling grid [User units]
        /// </summary>
        public virtual double IncrementY { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Number of points in the grid defined as [Row, Columns] 
        /// </summary>
        public virtual int[] GridNxM { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }

        /// <summary>
        /// Z Position for starting each touch routine on each point of the grid
        /// </summary>
        public virtual double MappingGridStartZ { get; set; } = 3;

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
        public virtual double RoutineXYSpeed { get; set; } = 550;

        /// <summary>
        /// Default Z Speed for Mapping Routines
        /// </summary>
        public virtual double RoutineZSpeed { get; set; } = 10;
    }
}
