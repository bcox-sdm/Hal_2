using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class YellowBuildVolumeLight : IoBoardBuildVolumeLightBase
    {
        public YellowBuildVolumeLight() : base(Light.YellowLight)
        {

        }
    }
}