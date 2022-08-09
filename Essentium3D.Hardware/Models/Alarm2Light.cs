using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Alarm2Light : IoBoardBuildVolumeLightBase
    {
        public Alarm2Light() : base(Light.Alarm2Light)
        {

        }
    }
}