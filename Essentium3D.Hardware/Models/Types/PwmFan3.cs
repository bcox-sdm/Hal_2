using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan3 : PwmFan, IPwmFan
    {
        public PwmFan3() : base(2)
        {
            FrequencyEvent = CommonEvents.PwmFan3Frequency;
            EnableEvent = CommonEvents.PwmFan3Enabled;
            DutyCycleEvent = CommonEvents.PwmFan3DutyCycle;
        }
    }
}