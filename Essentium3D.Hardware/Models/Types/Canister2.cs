using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister2 : Canister
    {
        public Canister2() : base(2, AppEvents.Canister2Closed)
        { }
    }

}