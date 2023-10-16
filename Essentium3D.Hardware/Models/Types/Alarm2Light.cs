using Common.Events;

namespace Essentium3D.Hardware.Models
{         
    [HardwareInstance]
    public sealed class Alarm2Light : AlarmLight
    {
        public Alarm2Light() : base(1, CommonEvents.Alarm2LightOn)
        { }
    }
}