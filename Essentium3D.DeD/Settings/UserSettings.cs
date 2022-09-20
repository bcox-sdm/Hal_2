using Essentium3D.Hse.Settings;

namespace Essentium3D.DeD.Settings
{
    public class UserSettings : UserSettingsCommon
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
        /// Stores the default speed to move on Z
        /// </summary>
        public override double ZSpeed { get; set; } = 10;


        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public override double XYSpeed { get; set; } = 50;

        /// <summary>
        /// Default editor for opening logs in AgitoHMI
        /// </summary>
        public override string DefaultTextEditor { get; set; } = "notepad.exe";
    }
}
