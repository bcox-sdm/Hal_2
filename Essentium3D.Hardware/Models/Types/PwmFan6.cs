using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan6 : PwmFan, IPwmFan
    {
        public PwmFan6() : base(5)
        {
            FrequencyEvent = GatedEventBase.LookUpEvent<IntArgs>(gEventID.PwmFan6Frequency);
            EnableEvent = GatedEventBase.LookUpEvent<BoolArgs>(gEventID.PwmFan6Enabled);
            DutyCycleEvent = GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.PwmFan6DutyCycle);
        }
    }
}