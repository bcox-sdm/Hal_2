using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class UserSettings : HseSerializableSettings
    {
        //TODO: Maybe add Toolhead Offsets
        /// <summary>
        /// Standby Temperature for H0
        /// </summary>
        public virtual double[] ToolheadStandbyTemps { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        public virtual double XYDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        public virtual double ZDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        public virtual double EDistance { get; set; }

        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public virtual double XYSpeed { get; set; }

        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        public virtual double ZSpeed { get; set; }

        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        public virtual double ESpeed { get; set; }

        /// <summary>
        /// Temperature in celsius for bellow park to activate on
        /// </summary>
        public virtual int? BellowParkThresholdTemp { get; set; }

        /// <summary>
        /// Period in ms for thales bellow park timer to poll for HT temps
        /// </summary>
        public virtual int? BellowParkTimer { get; set; }

        /// <summary>
        /// If true, the Open Door state will not do an initial check for the z-prime sensor functionality
        /// </summary>
        public virtual bool? BypassOpenDoorZPrimeCheck { get; set; }

        /// <summary>
        /// Default editor for opening logs in AgitoHMI
        /// </summary>
        public virtual string DefaultTextEditor { get; set; }

        /// <summary>
        /// Deprecated: Used for experimenting with cooldown wait when resuming pause
        /// </summary>
        public virtual bool WaitForCooldownOnResume { get; set; }
    }
}
