using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan3 : PwmFan, IPwmFan
    {
        public PwmFan3() : base(2)
        {
            FrequencyEvent = AppEvents.PwmFan3Frequency;
            EnableEvent = AppEvents.PwmFan3Enabled;
            DutyCycleEvent = AppEvents.PwmFan3DutyCycle;
        }
    }
}