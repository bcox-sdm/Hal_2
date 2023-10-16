using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InnerBedHeater : Heater
    {
        public InnerBedHeater() : base(2, CommonEvents.InnerBedHeaterEnabled, 
                                          CommonEvents.InnerBedHeaterSetpoint,
                                          CommonEvents.InnerBedHeaterTemperature)
        { }
    }
}