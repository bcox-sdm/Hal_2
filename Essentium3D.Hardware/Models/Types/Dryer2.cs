using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Dryer2 : Dryer
    {
        public Dryer2() : base(1, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Dryer2On))
        { }
    }
}