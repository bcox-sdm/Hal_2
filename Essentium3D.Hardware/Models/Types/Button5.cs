using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button5 : ButtonDevice
    {
        public Button5() : base(4)
        {
            EventToSend = AppEvents.Button5Pressed;
        }
    }
}