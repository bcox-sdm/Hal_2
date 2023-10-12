using Common.Events;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Right RTD and right 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater1 : Heater
    {
        public InfraredHeater1() : base(0, CommonEvents.InfraredHeater1Enabled,
                                           CommonEvents.InfraredHeater1Setpoint,
                                           CommonEvents.InfraredHeater1Temperature)
        {}
    }
}