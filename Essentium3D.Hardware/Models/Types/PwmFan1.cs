using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmFan1 : PwmFan, IPwmFan
    {
        public PwmFan1() : base(0)
        {
            FrequencyEvent = GatedEventBase.LookUpEvent<IntArgs>(gEventID.PwmFan1Frequency);
            EnableEvent = GatedEventBase.LookUpEvent<BoolArgs>(gEventID.PwmFan1Enabled);
            DutyCycleEvent = GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.PwmFan1DutyCycle);
        }
    }
}