using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BuildVolumeLightSettings : HseSerializableSettings<BuildVolumeLightSettings>
    {
        public virtual char BuildVolumeLights1Port { get; set; } = 'A';

        public virtual int BuildVolumeLights1Output { get; set; } = 1;

        public virtual char BuildVolumeLights2Port { get; set; } = 'A';

        public virtual int BuildVolumeLights2Output { get; set; } = 2;
    }
}