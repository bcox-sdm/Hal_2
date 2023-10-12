using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan2 : PwmFan, IPwmFan
    {
        public PwmFan2() : base(1)
        {
            FrequencyEvent = CommonEvents.PwmFan2Frequency;
            EnableEvent = CommonEvents.PwmFan2Enabled;
            DutyCycleEvent = CommonEvents.PwmFan2DutyCycle;
        }
    }
}