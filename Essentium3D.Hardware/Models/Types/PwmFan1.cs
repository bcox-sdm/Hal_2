using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan1 : PwmFan, IPwmFan
    {
        public PwmFan1() : base(0)
        {

        }
    }
}