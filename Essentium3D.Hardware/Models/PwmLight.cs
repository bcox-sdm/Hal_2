using Essentium3D.Peripherals.LL.SerialFan;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class PwmLight : PwmIoDeviceBase
    {
        public PwmLight(int id) : base(Map(id))
        {

        }

        private static PWMChannel Map(int id)
        {
            return new Dictionary<int, PWMChannel>()
            {
                [0] = PWMChannel.BVLight1,
                [1] = PWMChannel.BVLight2,
            }[id];
        }
    }
}