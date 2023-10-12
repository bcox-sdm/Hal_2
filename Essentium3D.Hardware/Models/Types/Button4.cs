using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button4 : ButtonDevice
    {
        public Button4() : base(3, CommonEvents.Button4Pressed)
        { }
    }

}