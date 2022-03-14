using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BedSettings : HseSerializableSettings
    {
        /// <summary>
        /// Wait time after starting Z home to start XY home
        /// </summary>
        public virtual int HomeWait { get; set; }

        /// <summary>
        /// Controls the speed for fast search touch routines
        /// </summary>
        public virtual double TouchFastSpeed { get; set; }

        /// <summary>
        /// Controls speed for low search touch routines
        /// </summary>
        public virtual double TouchLowSpeed { get; set; }

        /// <summary>
        /// Bed Home Position
        /// </summary>
        public virtual double HomePosition { get; set; }

        /// <summary>
        /// Minimum allowed position for Bed
        /// </summary>
        public virtual double MinLimit { get; set; }

        /// <summary>
        /// Maximum allowed position for Bed
        /// </summary>
        public virtual double MaxLimit { get; set; }

        /// <summary>
        /// Relative distance measured from Home Position to help set MaxLimit
        /// </summary>
        public virtual double MaxLimOffset { get; set; }

        /// <summary>
        /// X, Y, Z Position for Rough touch Initial Search
        /// </summary>
        public virtual double[] RoughTouchPosition { get; set; }

        /// <summary>
        /// Maximum allowed parallel offset compensation during Bed leveling calculations
        /// Helps to avoid errors on calculation due bad sampling
        /// </summary>
        public virtual double MaxOffsetCompensationLimit { get; set; }

        /// <summary>
        /// Min Limit for Rough Touch routine
        /// </summary>
        public virtual double MinZ { get; set; }

        /// <summary>
        /// Bed Safe distance before starting bed routines (Not include Bed Mapping and ABL)
        /// </summary>
        public virtual double SafeDistance { get; set; }

        /// <summary>
        /// Default XY Speed for Bed Routines
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Bed Routines
        /// </summary>
        public virtual double RoutineZSpeed { get; set; }
    }
}
