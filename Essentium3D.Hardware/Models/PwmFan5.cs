using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan5 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan5(int frequency) : base(PWMChannel.Fan5, frequency)
        {

        }
    }
}