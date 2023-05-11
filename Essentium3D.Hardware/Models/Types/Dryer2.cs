using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Dryer2 : Dryer
    {
        public Dryer2() : base(1)
        {
            EventToSend = AppEvents.Dryer2On;
        }
    }
}