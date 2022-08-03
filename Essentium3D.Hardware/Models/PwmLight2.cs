using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight2 : PwmIoDeviceBase, IPwmLight
    {
        public PwmLight2() : base(PWMChannel.BVLight2)
        {

        }
    }
}