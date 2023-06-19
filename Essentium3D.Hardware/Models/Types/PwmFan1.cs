using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan1 : PwmFan, IPwmFan
    {
        public PwmFan1() : base(0)
        {
            FrequencyEvent = AppEvents.PwmFan1Frequency;
            EnableEvent = AppEvents.PwmFan1Enabled;
            DutyCycleEvent = AppEvents.PwmFan1DutyCycle;
        }
    }
}