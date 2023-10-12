using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class SpareLight : BuildVolumeLight
    {
        public SpareLight() : base(Enums.LightColor.Other, CommonEvents.SpareLightOn)
        { }
    }
}