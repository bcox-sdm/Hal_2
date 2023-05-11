using CommonApp;
using CommonApp.Events;
using Essentium3D.Hardware.Enums;
using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class RedBuildVolumeLight : BuildVolumeLight
    {
        public RedBuildVolumeLight() : base(LightColor.Red)
        {
            EventToSend = AppEvents.RedBuildVolumeLightOn;
        }
    }
}