using Common.Events;
using Essentium3D.Hardware.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class RedBuildVolumeLight : BuildVolumeLight
    {
        public RedBuildVolumeLight() : base(LightColor.Red, CommonEvents.RedBuildVolumeLightOn)
        { }
    }
}