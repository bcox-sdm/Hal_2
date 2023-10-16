using Essentium3D.Support.Interfaces;
using Essentium3D.IOBoard.IOBoardLib;
using System;
using Essentium.Communications;
using Essentium3D.Hardware.Models;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance(true)]
    public sealed class IoBoardV1 : IOBoardDevice, IHardware
    {
        public IoBoardV1(ICommunicationHandler communicationHandler) : base(communicationHandler)
        {

        }

        public IoBoardV1()
        {

        }

        private static IoBoardV1 _device = new IoBoardV1();
        public static IoBoardV1 Instance
        {
            get { return _device; }
        }

        public static void ForceCommunicationHandler(ICommunicationHandler communicationHandler)
        {
            IoBoardV1._device = new IoBoardV1(communicationHandler);
        }
    }
}