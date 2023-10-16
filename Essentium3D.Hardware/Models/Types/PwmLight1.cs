using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight1 : PwmLight, IPwmLight
    {
        public PwmLight1() : base(0)
        {
            FrequencyEvent = CommonEvents.PwmLight1Frequency;
            EnableEvent = CommonEvents.PwmLight1Enabled;
            DutyCycleEvent = CommonEvents.PwmLight1DutyCycle;
        }
    }
}