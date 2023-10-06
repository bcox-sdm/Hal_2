using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button4 : ButtonDevice
    {
        public Button4() : base(3, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button4Pressed))
        { }
    }

}