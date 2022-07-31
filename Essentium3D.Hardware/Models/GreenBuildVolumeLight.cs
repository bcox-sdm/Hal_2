namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class GreenBuildVolumeLight : IoBoardBuildVolumeLightBase
    {
        public GreenBuildVolumeLight() : base(IOBoard.IOBoardLib.Enums.Light.GreenLight)
        {

        }
    }
}