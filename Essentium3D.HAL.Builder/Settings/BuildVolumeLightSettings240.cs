using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class BuildVolumeLightSettings240 : BuildVolumeLightSettingsBase<BuildVolumeLightSettings240>
    {
        public override char BuildVolumeLights1Port { get; set; } = 'E';

        public override int BuildVolumeLights1Output { get; set; } = 3;

        public override char BuildVolumeLights2Port { get; set; } = 'F';

        public override int BuildVolumeLights2Output { get; set; } = 3;
    }
}