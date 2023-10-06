using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Left RTD and left 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class OuterBedHeater : Heater
    {
        public OuterBedHeater() : base(3, GatedEventBase.LookUpEvent<BoolArgs>(gEventID.OuterBedHeaterEnabled),
                                          GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.OuterBedHeaterSetpoint),
                                          GatedEventBase.LookUpEvent<DoubleArgs>(gEventID.OuterBedHeaterTemperature))
        { }
    }
}