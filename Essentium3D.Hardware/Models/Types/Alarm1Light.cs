using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Alarm1Light : AlarmLight
    {
        public Alarm1Light() : base(0, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Alarm1LightOn))
        { }
    }
}