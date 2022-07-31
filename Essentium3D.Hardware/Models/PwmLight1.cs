using Essentium3D.Hardware.Interfaces;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight1 : PwmIoDeviceBase, IPwmLight
    {
        public PwmLight1(int frequency) : base(PWMChannel.BVLight1, frequency)
        {

        }
    }
}