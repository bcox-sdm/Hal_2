using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight1 : PwmLight, IPwmLight
    {
        public PwmLight1() : base(0)
        {

        }
    }
}