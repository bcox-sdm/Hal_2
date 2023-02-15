using Essentium3D.Peripherals.LL.SerialFan;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class PwmBlower : PwmIoDeviceBase
    {
        public PwmBlower(int id) : base(Map(id))
        {

        }

        private static PWMChannel Map(int id)
        {
            return new Dictionary<int, PWMChannel>()
            {
                [0] = PWMChannel.Blower1,
                [1] = PWMChannel.Blower2,
            }[id];
        }
    }
}