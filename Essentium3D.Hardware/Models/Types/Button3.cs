using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button3 : ButtonDevice
    {
        public Button3() : base(2, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button3Pressed))
        { }
    }

}