using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower2 : PwmIoDeviceBase, IPwmBlower
    {
        public PwmBlower2(int frequency) : base(PWMChannel.Blower2, frequency)
        {

        }
    }
}