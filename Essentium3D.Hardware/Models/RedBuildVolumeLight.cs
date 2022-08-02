using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class RedBuildVolumeLight : IoBoardBuildVolumeLightBase
    {
        public RedBuildVolumeLight() : base(Light.RedLight)
        {

        }
    }
}