using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Dryer1 : Dryer
    {
        public Dryer1() : base(0, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Dryer1On))
        { }
    }

}