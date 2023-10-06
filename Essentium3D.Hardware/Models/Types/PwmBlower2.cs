using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class PwmBlower2 : PwmBlower, IPwmBlower
    {
        public PwmBlower2() : base(1)
        {
            FrequencyEvent = GatedEventBase.LookUpEvent<IntArgs>(gEventID.PwmBlower2Frequency);
            EnableEvent = GatedEventBase.LookUpEvent<BoolArgs>(gEventID.PwmBlower2Enabled);
            DutyCycleEvent = GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.PwmBlower2DutyCycle);
        }
    }
}