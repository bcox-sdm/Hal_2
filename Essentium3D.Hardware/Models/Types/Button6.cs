using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button6 : ButtonDevice
    {
        public Button6() : base(5, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button6Pressed))
        { }
    }

}