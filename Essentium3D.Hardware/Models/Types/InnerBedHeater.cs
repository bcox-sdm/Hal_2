using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InnerBedHeater : Heater
    {
        public InnerBedHeater() : base(2)
        {
            HeaterEnabledEvent = AppEvents.InnerBedHeaterEnabled;
            HeaterSetpointEvent = AppEvents.InnerBedHeaterSetpoint;
            HeaterTemperatureEvent = AppEvents.InnerBedHeaterTemperature;
        }
    }
}