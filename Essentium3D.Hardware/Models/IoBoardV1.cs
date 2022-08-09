using Essentium3D.Support.Interfaces;
using Essentium3D.IOBoard.IOBoardLib;
using System;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance(true)]
    public sealed class IoBoardV1 : IOBoardDevice, IHardware
    {
        public static IoBoardV1 Instance { get; } = new IoBoardV1();

        private IoBoardV1()
        {

        }
    }
}