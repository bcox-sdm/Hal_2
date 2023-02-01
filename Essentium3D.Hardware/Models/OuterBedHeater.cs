using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Left RTD and left 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class OuterBedHeater : IoBoardHeaterBase
    {
        public OuterBedHeater() : base(HeaterChannel.OuterBed)
        {
        }
    }
}