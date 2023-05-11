using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister3 : Canister
    {
        public Canister3() : base(3)
        {
            EventToSend = AppEvents.Canister3Closed;
        }
    }

}