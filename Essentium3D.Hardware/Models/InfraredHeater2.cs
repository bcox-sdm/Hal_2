using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Back RTD and back heater
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater2 : IoBoardHeaterBase
    {
        public InfraredHeater2() : base(HeaterChannel.IR2)
        {

        }
    }
}