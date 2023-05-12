using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower1 : PwmBlower, IPwmBlower
    {
        public PwmBlower1() : base(0)
        {
            FrequencyEvent = AppEvents.PwmBlower1Frequency;
            EnableEvent = AppEvents.PwmBlower1Enabled;
            DutyCycleEvent = AppEvents.PwmBlower1DutyCycle;
        }
    }
}