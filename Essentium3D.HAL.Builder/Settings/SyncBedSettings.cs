using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class SyncBedSettings : HseSerializableSettings
    {
        /// <summary>
        /// Phase for Z2 axis
        /// </summary>
        public virtual double PhaseZ2 { get; set; }

        /// <summary>
        /// Phase for Z3 axis
        /// </summary>
        public virtual double PhaseZ3 { get; set; }

        /// <summary>
        /// Error limit for convergency metric
        /// </summary>
        public virtual double BedLevelingErrorLimit { get; set; }

        /// <summary>
        /// Maximum number of allowed iterations, Error will be triggered if exceed
        /// </summary>
        public virtual double MaxBedLevelingIterations { get; set; }

        /// <summary>
        /// Maximum total allowed phase limit, \\TODO: Merge develop to include total phase metric
        /// </summary>
        public virtual double MaxPhaseLimit { get; set; }

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get; set; }

        /// <summary>
        /// Coordinates of Z1 Screw with reference to Z1(0,0)
        /// </summary>
        public virtual float[] Z1ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of Z2 Screw with reference to Z1(0,0)
        /// </summary>
        public virtual float[] Z2ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of Z3 Screw with reference to Z1 (0,0)
        /// </summary>
        public virtual float[] Z3ScrewCrdnts { get; set; }

        /// <summary>
        /// Coordinates of T0 tooltip home position with reference to Z1(0,0)
        /// </summary>
        public virtual float[] T0inScrewCrdnts { get; set; }

        /// <summary>
        /// Z Start position for each ABL position.  
        /// </summary>
        public virtual double ZStartTouchPosition { get; set; }

        /// <summary>
        /// Safe distance before starting Sync Bed routines
        /// </summary>
        public virtual double SafeDistance { get; set; }

        /// <summary>
        /// Default XY Speed for Sync Bed Routines
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Sync Bed Routines
        /// </summary>
        public virtual double RoutineZSpeed { get; set; }

        /// <summary>
        /// Enable Synchorinized Bed Homing
        /// </summary>
        public virtual bool SkipSyncedHome { get; set; }

        /// <summary>
        /// Desired Home Speed for initial search
        /// </summary>
        public virtual double SyncHomeSpeed { get; set; }

        /// <summary>
        /// Timeout for user program response to reset sync axes
        /// </summary>
        public virtual int TimeOut_ResetAxis { get; set; }

        /// <summary>
        /// Timeout for user program response to reset desync axes
        /// </summary>
        public virtual double TimeOut_Desync { get; set; }
    }
}