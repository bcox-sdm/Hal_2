using Essentium3D.Peripherals.LL.SerialFan;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class PwmFan : PwmIoDeviceBase
    {
        public PwmFan(int id) : base(Map(id))
        {

        }

        private static PWMChannel Map(int id)
        {
            return new Dictionary<int, PWMChannel>()
            {
                [0] = PWMChannel.Fan1,
                [1] = PWMChannel.Fan2,
                [2] = PWMChannel.Fan3,
                [3] = PWMChannel.Fan4,
                [4] = PWMChannel.Fan5,
                [5] = PWMChannel.Fan6,
            }[id];
        }
    }
}