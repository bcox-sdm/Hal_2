using Common.Events;
using Common.GatedEvents;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class AlarmLight : IoBoardBuildVolumeLightBase
    {
        public AlarmLight(int id, GatedEventWithArgs<DigitalStateArgs> EventToSend) : base(GetLightFrom(id), EventToSend)
        { }

        private static Light GetLightFrom(int id)
        {
            return new Dictionary<int, Light>()
            {
                [0] = Light.Alarm1Light,
                [1] = Light.Alarm2Light,
            }[id];
        }
    }
}