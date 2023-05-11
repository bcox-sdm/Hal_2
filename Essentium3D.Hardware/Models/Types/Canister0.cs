using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister0 : Canister
    {
        public Canister0() : base(0)
        {
            EventToSend = AppEvents.Canister0Closed;
        }
    }
}