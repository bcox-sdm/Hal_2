using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister1 : Canister
    {
        public Canister1() : base(1)
        {
            EventToSend = AppEvents.Canister1Closed;
        }
    }

}