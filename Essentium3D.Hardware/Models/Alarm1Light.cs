using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Alarm1Light : IoBoardBuildVolumeLightBase
    {
        public Alarm1Light() : base(Light.Alarm1Light)
        {

        }
    }
}