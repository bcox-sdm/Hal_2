using Common.Config;
using System.Collections.Generic;

namespace CommonNet6.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class UserSettingsCommon : HseSerializableSettings<UserSettingsCommon>
    {
        //TODO: Move to Inherited HseUserSettings
        /// <summary>
        /// Standby Temperature for H0
        /// </summary>
        public virtual double[] ToolheadStandbyTemps { get; set; } = new double[] { 100, 100 };

        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        public virtual double XYDistance { get; set; } = 100;

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        public virtual double ZDistance { get; set; } = 20;

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        public virtual double EDistance { get; set; } = 10;

        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public virtual double XYSpeed { get; set; } = 100;

        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        public virtual double ZSpeed { get; set; } = 50;

        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        public virtual double ESpeed { get; set; } = 5;

        /// <summary>
        /// Default editor for opening logs in AgitoHMI
        /// </summary>
        public virtual string DefaultTextEditor { get; set; } = "notepad.exe";
    }
}
