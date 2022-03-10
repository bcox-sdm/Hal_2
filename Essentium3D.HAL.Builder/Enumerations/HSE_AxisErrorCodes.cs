
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Enumerations
{
    /// <summary>
    /// Enumeration that contains the Axis Codes of the machine
    /// </summary>
    [Flags]
    public enum HSE_AxisErrorCodes
    {
        NO_ERROR = 0,
        OVER_VOLTAGE = 1 << 0,
        UNDER_VOLTAGE = 1 << 1,
        OVER_CURRENT = 1 << 2,
        DRIVE_OVER_TEMP = 1 << 3,
        MOTOR_OVERSPEED = 1 << 4,
        MOTOR_OVERTEMP = 1 << 5,
        FEEDBACK_ERROR = 1 << 6,
        FORWARD_LIMIT = 1 << 7,
        REVERSE_LIMIT = 1 << 8,
        POSITION_ERROR = 1 << 9,
        VELOCITY_ERROR = 1 << 10,
        COMMUTATION_ERROR = 1 << 11,
        CONNECTION_ERROR = 1 << 12,
        VENDOR_INTERNAL_ERROR = 1 << 13,
        SHORT_PHASE = 1 << 14,
        USER_ABORT = 1 << 15,
        PHASE_OVER_CURRENT = 1 << 16,
        BUS_VOLTAGE_ERROR = 1 << 17,
        AC_POWER_ERROR = 1 << 18,
        STO_ERROR = 1 << 19,
        EXTERNAL_FAULT = 1 << 20,
        CNC_MOTION_ERROR = 1 << 21,
        IO_ERROR = 1 << 22,
        MOTOR_OVERCURRENT = 1 << 23,
        DRIVER_OVERCURRENT = 1 << 24,
        MOTOR_STUCK = 1 << 25,
        CRITICAL_ERROR = DRIVE_OVER_TEMP | OVER_VOLTAGE | UNDER_VOLTAGE | MOTOR_OVERTEMP | COMMUTATION_ERROR | CONNECTION_ERROR | SHORT_PHASE | BUS_VOLTAGE_ERROR | STO_ERROR | DRIVER_OVERCURRENT,
        NON_CRITICAL_ERROR = ~NO_ERROR & ~CRITICAL_ERROR

    }

}
