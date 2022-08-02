using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower1 : PwmIoDeviceBase, IPwmBlower
    {
        public PwmBlower1() : base(PWMChannel.Blower1)
        {

        }
    }
}