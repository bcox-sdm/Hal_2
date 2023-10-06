using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmLight1 : PwmLight, IPwmLight
    {
        public PwmLight1() : base(0)
        {
            FrequencyEvent = GatedEventBase.LookUpEvent<IntArgs>(gEventID.PwmLight1Frequency);
            EnableEvent = GatedEventBase.LookUpEvent<BoolArgs>(gEventID.PwmLight1Enabled);
            DutyCycleEvent = GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.PwmLight1DutyCycle);
        }
    }
}