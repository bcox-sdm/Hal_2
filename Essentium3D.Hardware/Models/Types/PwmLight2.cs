using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight2 : PwmLight, IPwmLight
    {
        public PwmLight2() : base(1)
        {
            FrequencyEvent = AppEvents.PwmLight2Frequency;
            EnableEvent = AppEvents.PwmLight2Enabled;
            DutyCycleEvent = AppEvents.PwmLight2DutyCycle;
        }
    }
}