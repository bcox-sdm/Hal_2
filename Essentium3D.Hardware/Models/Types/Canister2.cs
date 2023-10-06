using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister2 : Canister
    {
        public Canister2() : base(2, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister2Closed))
        { }
    }

}