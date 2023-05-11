using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{         
    [HardwareInstance]
    public sealed class Alarm2Light : AlarmLight
    {
        public Alarm2Light() : base(1)
        {
            EventToSend = AppEvents.Alarm2LightOn;
        }
    }
}