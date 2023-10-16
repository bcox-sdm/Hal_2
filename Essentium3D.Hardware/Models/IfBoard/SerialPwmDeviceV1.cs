using Essentium3D.Support.Interfaces;
using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium.Communications;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance(true)]
    public sealed class SerialPwmDeviceV1 : SerialFanDevice, IHardware
    {
        private static SerialPwmDeviceV1 _device = new SerialPwmDeviceV1();
        public static SerialPwmDeviceV1 Instance { get { return _device; }   } 

        public SerialPwmDeviceV1()
        {

        }

        public SerialPwmDeviceV1(ICommunicationHandler communicationHandler) : base(communicationHandler) 
        {

        }

        public static void ForceCommunicationHandler(ICommunicationHandler communicationHandler) {
            SerialPwmDeviceV1._device = new SerialPwmDeviceV1(communicationHandler);

        }
    }
}