using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan3 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan3(int frequency) : base(PWMChannel.Fan3, frequency)
        {

        }
    }
}