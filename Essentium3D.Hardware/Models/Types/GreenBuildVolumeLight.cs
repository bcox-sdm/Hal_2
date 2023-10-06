using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class GreenBuildVolumeLight : BuildVolumeLight
    {
        public GreenBuildVolumeLight() : base(LightColor.Green, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.GreenBuildVolumeLightOn))
        { }
   }
}