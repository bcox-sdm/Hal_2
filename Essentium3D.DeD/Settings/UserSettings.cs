using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;

namespace Essentium3D.DeD.Settings
{
    public class UserSettings : HseSerializableSettings<UserSettings>
    {

        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        public double XYDistance { get; set; } = 100;

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        public double ZDistance { get; set; } = 20;

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        public double EDistance { get; set; } = 10;

        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        public double ZSpeed { get; set; } = 10;


        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public double XYSpeed { get; set; } = 50;

        /// <summary>
        /// Default editor for opening logs in AgitoHMI
        /// </summary>
        public string DefaultTextEditor { get; set; } = "notepad.exe";
        public double ExtruderRetractForABL { get; set; } = 20;
        public double ESpeed { get; internal set; } = 10;
    }
}
