using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan5 : PwmFan, IPwmFan
    {
        public PwmFan5() : base(4)
        {
            FrequencyEvent = AppEvents.PwmFan5Frequency;
            EnableEvent = AppEvents.PwmFan5Enabled;
            DutyCycleEvent = AppEvents.PwmFan5DutyCycle;
        }
    }
}