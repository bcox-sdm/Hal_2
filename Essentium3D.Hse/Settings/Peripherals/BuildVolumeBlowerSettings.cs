using Common.Config;

using System;

namespace Essentium3D.Hse.Settings.Peripherals
{
    // JJF -- move to file, see CheckPeripheralMcodeStatus->SetBuildVolumeBlowerFans()
    public class BuildVolumeBlowerSettings : HseSerializableSettings<BuildVolumeBlowerSettings>
    {
        /// <summary>
        /// Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
        /// </summary>
        /// <remarks>This limit should only apply to brushed motors not bldc motors</remarks>
        public double MaxSpeed { get; set; } = 60;

        /// <summary>
        /// The speed that the blowers will use when automatically triggered by the monitoring process. 
        /// </summary>
        public double AutoOnSpeed { get; set; } = 60;

        /// <summary>
        /// This speed will be used if it is greater than the <see cref="AutoOnSpeed"/>
        /// </summary>
        public double OverrideSpeed { get; set; } = 60;

        /// <summary>
        /// In units of C. The temperature at which <see cref="AutoOnSpeed"/> gets applied to the build volume blowers. 
        /// </summary>
        public double AutoOnTemperature { get; set; } = 45;

        /// <summary>
        /// When false, the <see cref="AutoOnSpeed"/> and <see cref="AutoOnTemperature"/> are ignored. 
        /// NOTE: It is dangerous to disable monitoring because the heaters can burn out. 
        /// </summary>
        public bool DisableTemperatureMonitoring { get; set; } = true;

        /// <summary>
        /// The amount of time the blowers will stay on for when triggered by monitoring
        /// </summary>
        public double AutoOnTimeMinutes { get; set; } = 1.0;

        /// <summary>
        /// The rate at which the control loop is updated.
        /// </summary>
        public TimeSpan ControlPeriod { get; set; } = TimeSpan.FromMilliseconds(1500);
    }
}
