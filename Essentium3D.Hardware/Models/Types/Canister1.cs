using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister1 : Canister
    {
        public Canister1() : base(1, CommonEvents.Canister1Closed)
        { }
    }

}