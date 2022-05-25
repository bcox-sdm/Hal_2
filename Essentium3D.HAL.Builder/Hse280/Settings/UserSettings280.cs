using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse280.Settings
{
    public class UserSettings280 : UserSettingsCommon
    {
        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        public override double XYDistance { get; set; } = 100;

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        public override double ZDistance { get; set; } = 20;

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        public override double EDistance { get; set; } = 10;

        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public override double XYSpeed { get; set; } = 250;

        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        public override double ZSpeed { get; set; } = 50;

        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        public override double ESpeed { get; set; } = 10;

        /// <summary>
        /// Temperature in celsius for bellow park to activate on
        /// </summary>
        public virtual int? BellowParkThresholdTemp { get; set; } = 150;

        /// <summary>
        /// Period in ms for thales bellow park timer to poll for HT temps
        /// </summary>
        public virtual int? BellowParkTimer { get; set; } = 300000;

        /// <summary>
        /// If true, the Open Door state will not do an initial check for the z-prime sensor functionality
        /// </summary>
        public virtual bool? BypassOpenDoorZPrimeCheck { get; set; } = false;

        /// <summary>
        /// Default editor for opening logs in AgitoHMI
        /// </summary>
        public override string DefaultTextEditor { get; set; } = "notepad.exe";

        /// <summary>
        /// Deprecated: Used for experimenting with cooldown wait when resuming pause
        /// </summary>
        public virtual bool WaitForCooldownOnResume { get; set; } = false;
    }
}
