using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button3 : ButtonDevice
    {
        public Button3() : base(2)
        {
            EventToSend = AppEvents.Button3Pressed;
        }
    }

}