using Essentium3D.Support.Interfaces;
using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance(true)]
    public sealed class SerialPwmDeviceV1 : SerialFanDevice, IHardware
    {
        public static SerialPwmDeviceV1 Instance { get; } = new SerialPwmDeviceV1();

        private SerialPwmDeviceV1()
        {

        }
    }
}