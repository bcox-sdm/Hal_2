using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BuildVolumeLightSettings : HseSerializableSettings
    {
        public virtual char BuildVolumeLights1Port { get; set; }

        public virtual int BuildVolumeLights1Output { get; set; }

        public virtual char BuildVolumeLights2Port { get; set; }

        public virtual int BuildVolumeLights2Output { get; set; }
    }
}