using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower1 : PwmBlower, IPwmBlower
    {
        public PwmBlower1() : base(0)
        {
            FrequencyEvent = CommonEvents.PwmBlower1Frequency;
            EnableEvent = CommonEvents.PwmBlower1Enabled;
            DutyCycleEvent = CommonEvents.PwmBlower1DutyCycle;
        }
    }
}