using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button2 : ButtonDevice
    {
        public Button2() : base(1)
        {
            EventToSend = AppEvents.Button2Pressed;
        }
    }

}