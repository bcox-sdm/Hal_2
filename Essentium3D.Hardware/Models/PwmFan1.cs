using Essentium3D.Hardware.Interfaces;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan1 : PwmIoDeviceBase, IPwmFan
    {
        public PwmFan1(int frequency) : base(PWMChannel.Fan1, frequency)
        {

        }
    }
}