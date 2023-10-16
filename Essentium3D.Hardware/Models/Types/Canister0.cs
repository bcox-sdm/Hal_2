using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister0 : Canister
    {
        public Canister0() : base(0, CommonEvents.Canister0Closed)
        { }
    }
}