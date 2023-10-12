using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Alarm1Light : AlarmLight
    {
        public Alarm1Light() : base(0, CommonEvents.Alarm1LightOn)
        { }
    }
}