using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan3 : PwmFan, IPwmFan
    {
        public PwmFan3() : base(2)
        {
            FrequencyEvent = GatedEventBase.LookUpEvent<IntArgs>(gEventID.PwmFan3Frequency);
            EnableEvent = GatedEventBase.LookUpEvent<BoolArgs>(gEventID.PwmFan3Enabled);
            DutyCycleEvent = GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.PwmFan3DutyCycle);
        }
    }
}