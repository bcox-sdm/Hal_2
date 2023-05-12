using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister4 : Canister
    {
        public Canister4() : base(4, AppEvents.Canister4Closed)
        { }
    }

}