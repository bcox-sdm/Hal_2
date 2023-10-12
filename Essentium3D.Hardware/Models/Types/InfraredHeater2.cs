using Common.Events;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Back RTD and back heater
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater2 : Heater
    {
        public InfraredHeater2() : base(1, CommonEvents.InfraredHeater2Enabled,
                                           CommonEvents.InfraredHeater2Setpoint,
                                           CommonEvents.InfraredHeater2Temperature)
        { }
    }
}