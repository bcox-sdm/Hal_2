using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.Hse280.Settings
{
    public class BuildVolumeLightSettings : BuildVolumeLightSettingsBase<BuildVolumeLightSettings>
    {
        public override char BuildVolumeLights1Port { get; set; } = 'A';

        public override int BuildVolumeLights1Output { get; set; } = 1;

        public override char BuildVolumeLights2Port { get; set; } = 'A';

        public override int BuildVolumeLights2Output { get; set; } = 2;
    }
}