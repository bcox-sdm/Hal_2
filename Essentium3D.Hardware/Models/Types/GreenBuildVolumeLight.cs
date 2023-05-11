using CommonApp.Events;
using Essentium3D.Hardware.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class GreenBuildVolumeLight : BuildVolumeLight
    {
        public GreenBuildVolumeLight() : base(LightColor.Green)
        {
            EventToSend = AppEvents.GreenBuildVolumeLightOn;
        }
    }
}