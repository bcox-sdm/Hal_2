using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Back RTD and back heater
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater2 : Heater
    {
        public InfraredHeater2() : base(1, AppEvents.InfraredHeater2Enabled, AppEvents.InfraredHeater2Setpoint, AppEvents.InfraredHeater2Temperature)
        { }
    }
}