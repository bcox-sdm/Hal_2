using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan6 : PwmFan, IPwmFan
    {
        public PwmFan6() : base(5)
        {
            FrequencyEvent = AppEvents.PwmFan6Frequency;
            EnableEvent = AppEvents.PwmFan6Enabled;
            DutyCycleEvent = AppEvents.PwmFan6DutyCycle;
        }
    }
}