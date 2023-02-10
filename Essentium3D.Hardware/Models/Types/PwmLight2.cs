using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight2 : PwmLight, IPwmLight
    {
        public PwmLight2() : base(1)
        {

        }
    }
}