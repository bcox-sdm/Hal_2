using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button5 : ButtonDevice
    {
        public Button5() : base(4, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button5Pressed))
        { }
    }
}