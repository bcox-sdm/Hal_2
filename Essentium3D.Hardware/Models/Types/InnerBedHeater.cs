using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class InnerBedHeater : Heater
    {
        public InnerBedHeater() : base(2, AppEvents.InnerBedHeaterEnabled, AppEvents.InnerBedHeaterSetpoint, AppEvents.InnerBedHeaterTemperature)
        { }
    }
}