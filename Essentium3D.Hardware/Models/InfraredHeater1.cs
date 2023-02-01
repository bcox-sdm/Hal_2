using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Right RTD and right 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater1 : IoBoardHeaterBase
    {
        public InfraredHeater1() : base(HeaterChannel.IR1)
        {
        }
    }
}