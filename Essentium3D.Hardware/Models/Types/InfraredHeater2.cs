using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Back RTD and back heater
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater2 : Heater
    {
        public InfraredHeater2() : base(1, GatedEventBase.LookUpEvent<BoolArgs>(gEventID.InfraredHeater2Enabled),
                                           GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.InfraredHeater2Setpoint),
                                           GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.InfraredHeater2Temperature))
        { }
    }
}