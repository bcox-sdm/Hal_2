using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse280.Settings
{
    public class BuildVolumeLightSettings280 : BuildVolumeLightSettingsBase<BuildVolumeLightSettings280>
    {
        public override char BuildVolumeLights1Port { get; set; } = 'A';

        public override int BuildVolumeLights1Output { get; set; } = 1;

        public override char BuildVolumeLights2Port { get; set; } = 'A';

        public override int BuildVolumeLights2Output { get; set; } = 2;
    }
}