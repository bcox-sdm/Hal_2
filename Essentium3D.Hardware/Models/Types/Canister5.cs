using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister5 : Canister
    {
        public Canister5() : base(5, AppEvents.Canister5Closed)
        { }
    }

}