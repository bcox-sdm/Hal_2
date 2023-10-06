using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister3 : Canister
    {
        public Canister3() : base(3, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister3Closed))
        { }
    }

}