using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan5 : PwmFan, IPwmFan
    {
        public PwmFan5() : base(4)
        {
            FrequencyEvent = CommonEvents.PwmFan5Frequency;
            EnableEvent = CommonEvents.PwmFan5Enabled;
            DutyCycleEvent = CommonEvents.PwmFan5DutyCycle;
        }
    }
}