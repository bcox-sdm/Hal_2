using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{         
    [HardwareInstance]
    public sealed class Alarm2Light : AlarmLight
    {
        public Alarm2Light() : base(1, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Alarm2LightOn))
        { }
    }
}