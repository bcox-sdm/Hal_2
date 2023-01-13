using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    // JJF -- move to file, see CheckPeripheralMcodeStatus->SetBuildVolumeBlowerFans()
    public class BuildVolumeBlowerSettings : HseSerializableSettings<BuildVolumeBlowerSettings>
    {
        /// <summary>
        /// Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
        /// </summary>
        /// <remarks>This limit should only apply to brushed motors not bldc motors</remarks>
        public double BlowerSpeedMax { get; set; } = 60;

        /// <summary>
        /// The speed that the blowers will use when automatically triggered by the monitoring process. 
        /// </summary>
        public double AutoBlowerOnSpeed { get; set; } = 60;
    }
}
