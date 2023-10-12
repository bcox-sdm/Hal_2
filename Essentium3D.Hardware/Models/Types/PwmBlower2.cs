using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower2 : PwmBlower, IPwmBlower
    {
        public PwmBlower2() : base(1)
        {
            FrequencyEvent = CommonEvents.PwmBlower2Frequency;
            EnableEvent = CommonEvents.PwmBlower2Enabled;
            DutyCycleEvent = CommonEvents.PwmBlower2DutyCycle;
        }
    }
}