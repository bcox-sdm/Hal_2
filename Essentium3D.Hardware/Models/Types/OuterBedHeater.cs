using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Left RTD and left 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class OuterBedHeater : Heater
    {
        public OuterBedHeater() : base(3)
        {
            HeaterEnabledEvent = AppEvents.OuterBedHeaterEnabled;
            HeaterSetpointEvent = AppEvents.OuterBedHeaterSetpoint;
            HeaterTemperatureEvent = AppEvents.OuterBedHeaterTemperature;
        }
    }
}