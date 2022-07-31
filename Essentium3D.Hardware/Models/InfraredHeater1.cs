using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InfraredHeater1 : IoBoardHeaterBase
    {
        public InfraredHeater1() : base(HeaterChannel.IR1)
        {
        }
    }
}