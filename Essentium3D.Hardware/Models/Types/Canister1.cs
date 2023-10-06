using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister1 : Canister
    {
        public Canister1() : base(1, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister1Closed))
        { }
    }

}