using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister4 : Canister
    {
        public Canister4() : base(4, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Canister4Closed))
        { }
    }

}