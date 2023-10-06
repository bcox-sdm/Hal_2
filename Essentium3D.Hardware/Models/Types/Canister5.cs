using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister5 : Canister
    {
        public Canister5() : base(5, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister5Closed))
        { }
    }

}