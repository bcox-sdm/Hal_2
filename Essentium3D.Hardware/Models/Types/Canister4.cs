using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister4 : Canister
    {
        public Canister4() : base(4, CommonEvents.Canister4Closed)
        { }
    }

}