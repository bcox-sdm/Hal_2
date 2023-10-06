using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button2 : ButtonDevice
    {
        public Button2() : base(1, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button2Pressed))
        { }
    }

}