using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower2 : PwmBlower, IPwmBlower
    {
        public PwmBlower2() : base(1)
        {
            FrequencyEvent = AppEvents.PwmBlower2Frequency;
            EnableEvent = AppEvents.PwmBlower2Enabled;
            DutyCycleEvent = AppEvents.PwmBlower2DutyCycle;
        }
    }
}