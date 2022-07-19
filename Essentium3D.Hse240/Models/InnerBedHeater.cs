using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hse240.Models
{
    public sealed class InnerBedHeater : IoBoardHeaterBase
    {
        public InnerBedHeater() : base(HeaterChannel.InnerBed)
        {
        }
    }
}