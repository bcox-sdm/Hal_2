using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class SpareLight : BuildVolumeLight
    {
        public SpareLight() : base(Enums.LightColor.Other, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.SpareLightOn))
        { }
    }
}