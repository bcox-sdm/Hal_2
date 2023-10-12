using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button3 : ButtonDevice
    {
        public Button3() : base(2, CommonEvents.Button3Pressed)
        { }
    }

}