using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hse240.Models
{
    public sealed class InfraredHeater2 : IoBoardHeaterBase
    {
        public InfraredHeater2() : base(HeaterChannel.IR2)
        {

        }
    }
}