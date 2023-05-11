using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button6 : ButtonDevice
    {
        public Button6() : base(5)
        {
            EventToSend = AppEvents.Button6Pressed;
        }
    }

}