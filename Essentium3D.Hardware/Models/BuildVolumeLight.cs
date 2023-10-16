using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Enums;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public class BuildVolumeLight : IoBoardBuildVolumeLightBase
    {
        public BuildVolumeLight(int id, GatedEventWithArgs<DigitalStateArgs> EventToSend) : base(IdMap(id), EventToSend)
        { }

        public BuildVolumeLight(LightColor color, GatedEventWithArgs<DigitalStateArgs> EventToSend) : base(ColorMap(color), EventToSend)
        { }

        private static Light ColorMap(LightColor color)
        {
            return IdMap((int)color);
        }

        private static Light IdMap(int id)
        {
            return new Dictionary<int, Light>()
            {
                [0] = Light.RedLight,
                [1] = Light.GreenLight,
                [2] = Light.YellowLight,
                [3] = Light.SpareLight,
            }[id];
        }
    }
}