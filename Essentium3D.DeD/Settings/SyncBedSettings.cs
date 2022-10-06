using Essentium3D.Hse.Models;

namespace Essentium3D.DeD.Settings
{
    public class SyncBedSettings : HseSerializableSettings<SyncBedSettings>
    {

        /// <summary>
        /// Phase for Z2 axis
        /// </summary>
        public virtual double PhaseZ2 { get; set; } = 0;

        /// <summary>
        /// Phase for Z3 axis
        /// </summary>
        public virtual double PhaseZ3 { get; set; } = 0;

        /// <summary>
        /// Error limit for convergency metric
        /// </summary>
        public virtual double BedLevelingErrorLimit { get; set; } = 0.5;

        /// <summary>
        /// Maximum number of allowed iterations, Error will be triggered if exceed
        /// </summary>
        public virtual double MaxBedLevelingIterations { get; set; } = 8;

        /// <summary>
        /// Maximum total allowed phase limit, \\TODO: Merge develop to include total phase metric
        /// </summary>
        public virtual double MaxPhaseLimit { get; set; } = 8;

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        public virtual double MinZ { get; set; } = -25;

        /// <summary>
        /// Coordinates of Z1 Screw with reference to Z1(0,0)
        /// </summary>
        public virtual float[] Z1ScrewCrdnts { get; set; } = new float[] { 0f, 0f, 0f };

        /// <summary>
        /// Coordinates of Z2 Screw with reference to Z1(0,0)
        /// </summary>
        public virtual float[] Z2ScrewCrdnts { get; set; } = new float[] { 719.2f, 902.3f, 0f };

        /// <summary>
        /// Coordinates of Z3 Screw with reference to Z1 (0,0)
        /// </summary>
        public virtual float[] Z3ScrewCrdnts { get; set; } = new float[] { 1438.5f, 0f, 0f };

        /// <summary>
        /// Coordinates of T0 tooltip home position with reference to Z1(0,0)
        /// </summary>
        public virtual float[] T0inScrewCrdnts { get; set; } = new float[] { 369.0f, 245f, 0f };

        /// <summary>
        /// Z Start position for each ABL position.  
        /// </summary>
        public virtual double ZStartTouchPosition { get; set; } = 25;

        /// <summary>
        /// Safe distance before starting Sync Bed routines
        /// </summary>
        public virtual double SafeDistance { get; set; } = 25;

        /// <summary>
        /// Default XY Speed for Sync Bed Routines
        /// </summary>
        public virtual double RoutineXYSpeed { get; set; } = 700;

        /// <summary>
        /// Default Z Speed for Sync Bed Routines
        /// </summary>
        public virtual double RoutineZSpeed { get; set; } = 30;

        /// <summary>
        /// Enable Synchorinized Bed Homing
        /// </summary>
        public virtual bool SkipSyncedHome { get; set; } = false;

        /// <summary>
        /// Desired Home Speed for initial search
        /// </summary>
        public virtual double SyncHomeSpeed { get; set; } = 30;

        /// <summary>
        /// Timeout for user program response to reset sync axes
        /// </summary>
        public virtual int TimeOut_ResetAxis { get; set; } = 6000;

        /// <summary>
        /// Timeout for user program response to reset desync axes
        /// </summary>
        public virtual double TimeOut_Desync { get; set; } = 6000;

        /// <summary>
        /// Retract Material on ABL
        /// </summary>
        public virtual double ExtruderRetractOnABL { get; set; } = 20;
    }
}