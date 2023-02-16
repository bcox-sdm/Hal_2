using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class YellowBuildVolumeLight : BuildVolumeLight
    {
        public YellowBuildVolumeLight() : base(Enums.LightColor.Yellow)
        {

        }
    }
}