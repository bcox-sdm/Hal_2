using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class YellowBuildVolumeLight : BuildVolumeLight
    {
        public YellowBuildVolumeLight() : base(Enums.LightColor.Yellow, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.YellowBuildVolumeLightOn))
        { }
    }
}