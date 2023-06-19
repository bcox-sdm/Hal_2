using CommonApp.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan4 : PwmFan, IPwmFan
    {
        public PwmFan4() : base(3)
        {
            FrequencyEvent = AppEvents.PwmFan4Frequency;
            EnableEvent = AppEvents.PwmFan4Enabled;
            DutyCycleEvent = AppEvents.PwmFan4DutyCycle;
        }
    }
}