using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain
{
    /// <summary>
    /// Enumeration that contains the Axis codes of the machine
    /// </summary>
    [Flags]
    public enum HSE_AxisCodes
    {
        NO_EVENT = 0,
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
        VENDOR_INTERNAL_ERROR = 1 << 13
    }
    
}
