using Essentium3D.Hardware.Interfaces;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan6 : PwmFan, IPwmFan
    {
        public PwmFan6() : base(5)
        {

        }
    }
}