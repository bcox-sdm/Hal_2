using Common.Events;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan4 : PwmFan, IPwmFan
    {
        public PwmFan4() : base(3)
        {
            FrequencyEvent = CommonEvents.PwmFan4Frequency;
            EnableEvent = CommonEvents.PwmFan4Enabled;
            DutyCycleEvent = CommonEvents.PwmFan4DutyCycle;
        }
    }
}