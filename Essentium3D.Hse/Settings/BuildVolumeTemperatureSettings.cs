using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    // JJF -- move to file, see CheckPeripheralMcodeStatus->SetBuildVolumeBlowerFans()
    public class BuildVolumeTemperatureSettings : HseSerializableSettings<BuildVolumeTemperatureSettings>
    {
        /// <summary>
        /// Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
        /// </summary>
        public double BuildVolumeSpeedMax { get; } = 60; 
        public double AutoBlowerOnSpeed { get; set; }
    }
}
