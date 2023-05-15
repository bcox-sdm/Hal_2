using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight1 : PwmLight, IPwmLight
    {
        public PwmLight1() : base(0)
        {
            FrequencyEvent = AppEvents.PwmLight1Frequency;
            EnableEvent = AppEvents.PwmLight1Enabled;
            DutyCycleEvent = AppEvents.PwmLight1DutyCycle;
        }
    }
}