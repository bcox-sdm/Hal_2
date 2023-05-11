using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Canister4 : Canister
    {
        public Canister4() : base(4)
        {
            EventToSend = AppEvents.Canister4Closed;
        }
    }

}