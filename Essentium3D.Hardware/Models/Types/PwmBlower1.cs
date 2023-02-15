using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower1 : PwmBlower, IPwmBlower
    {
        public PwmBlower1() : base(0)
        {

        }
    }
}