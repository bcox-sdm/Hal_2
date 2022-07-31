using Essentium3D.Hardware.Interfaces;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan6 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan6(int frequency) : base(PWMChannel.Fan6, frequency)
        {

        }
    }
}