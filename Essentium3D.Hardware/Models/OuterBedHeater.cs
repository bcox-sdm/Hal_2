using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class OuterBedHeater : IoBoardHeaterBase
    {
        public OuterBedHeater() : base(HeaterChannel.OuterBed)
        {
        }
    }
}