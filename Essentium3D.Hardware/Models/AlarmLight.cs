using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class AlarmLight : IoBoardBuildVolumeLightBase
    {
        public AlarmLight(int id) : base(GetLightFrom(id))
        {

        }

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