using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan2 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan2() : base(PWMChannel.Fan2)
        {

        }
    }
}