using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InnerBedHeater : IoBoardHeaterBase
    {
        public InnerBedHeater() : base(HeaterChannel.InnerBed)
        {
        }
    }
}