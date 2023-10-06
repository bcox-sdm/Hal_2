using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister0 : Canister
    {
        public Canister0() : base(0, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister0Closed))
        { }
    }
}