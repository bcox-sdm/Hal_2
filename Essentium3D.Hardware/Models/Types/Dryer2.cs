using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Dryer2 : Dryer
    {
        public Dryer2() : base(1, CommonEvents.Dryer2On)
        { }
    }
}