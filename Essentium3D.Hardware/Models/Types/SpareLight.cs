using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class SpareLight : BuildVolumeLight
    {
        public SpareLight() : base(Enums.LightColor.Other)
        {

        }
    }
}