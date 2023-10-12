using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister5 : Canister
    {
        public Canister5() : base(5, CommonEvents.Canister5Closed)
        { }
    }

}