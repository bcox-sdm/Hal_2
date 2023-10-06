using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Right RTD and right 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater1 : Heater
    {
        public InfraredHeater1() : base(0, GatedEventBase.LookUpEvent<BoolArgs>(gEventID.InfraredHeater1Enabled),
                                           GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.InfraredHeater1Setpoint),
                                           GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.InfraredHeater1Temperature))
        {}
    }
}