using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InnerBedHeater : Heater
    {
        public InnerBedHeater() : base(2, GatedEventBase.LookUpEvent<Common.Events.BoolArgs>(gEventID.InnerBedHeaterEnabled), 
                                          GatedEventBase.LookUpEvent<Common.Events.DoubleArgs>(gEventID.InnerBedHeaterSetpoint),
                                          GatedEventBase.LookUpEvent<Common.Events.DoubleArgs>(gEventID.InnerBedHeaterTemperature))
        { }
    }
}