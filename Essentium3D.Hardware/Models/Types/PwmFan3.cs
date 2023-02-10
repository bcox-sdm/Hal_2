using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan3 : PwmFan, IPwmFan
    {
        public PwmFan3() : base(2)
        {

        }
    }
}