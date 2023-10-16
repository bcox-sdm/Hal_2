using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight2 : PwmLight, IPwmLight
    {
        public PwmLight2() : base(1)
        {
            FrequencyEvent = CommonEvents.PwmLight2Frequency;
            EnableEvent = CommonEvents.PwmLight2Enabled;
            DutyCycleEvent = CommonEvents.PwmLight2DutyCycle;
        }
    }
}