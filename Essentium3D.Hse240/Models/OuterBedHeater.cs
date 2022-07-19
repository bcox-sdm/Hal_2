using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hse240.Models
{
    public sealed class OuterBedHeater : IoBoardHeater
    {
        public OuterBedHeater() : base(HeaterChannel.OuterBed)
        {
        }
    }
}