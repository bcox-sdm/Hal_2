using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan6 : PwmFan, IPwmFan
    {
        public PwmFan6() : base(5)
        {
            FrequencyEvent = CommonEvents.PwmFan6Frequency;
            EnableEvent = CommonEvents.PwmFan6Enabled;
            DutyCycleEvent = CommonEvents.PwmFan6DutyCycle;
        }
    }
}