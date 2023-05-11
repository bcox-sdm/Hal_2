using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    /// <summary>
    /// Right RTD and right 3 heater bank
    /// </summary>
    [HardwareInstance]
    public sealed class InfraredHeater1 : Heater
    {
        public InfraredHeater1() : base(0)
        {
            HeaterEnabledEvent = AppEvents.InfraredHeater1Enabled;
            HeaterSetpointEvent = AppEvents.InfraredHeater1Setpoint;
            HeaterSetpointEvent = AppEvents.InfraredHeater1Temperature;
        }
    }
}