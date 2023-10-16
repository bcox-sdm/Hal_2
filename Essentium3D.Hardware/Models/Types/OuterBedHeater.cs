using Common.Events;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Left RTD and left 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class OuterBedHeater : Heater
    {
        public OuterBedHeater() : base(3, CommonEvents.OuterBedHeaterEnabled,
                                          CommonEvents.OuterBedHeaterSetpoint,
                                          CommonEvents.OuterBedHeaterTemperature)
        { }
    }
}