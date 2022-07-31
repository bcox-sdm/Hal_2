using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan4 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan4(int frequency) : base(PWMChannel.Fan4, frequency)
        {

        }
    }
}