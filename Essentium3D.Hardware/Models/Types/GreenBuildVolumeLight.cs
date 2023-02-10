using Essentium3D.Hardware.Enums;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class GreenBuildVolumeLight : BuildVolumeLight
    {
        public GreenBuildVolumeLight() : base(LightColor.Green)
        {

        }
    }
}