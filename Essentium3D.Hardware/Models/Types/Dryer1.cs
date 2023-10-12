using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Dryer1 : Dryer
    {
        public Dryer1() : base(0, CommonEvents.Dryer1On)
        { }
    }

}