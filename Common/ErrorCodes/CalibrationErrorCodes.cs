using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ErrorCodes
{
    public enum CalibrationErrorCodes
    {
        UNKNOWN,
        TOUCH_SENSOR_STUCK,
        OFFSET_EXCEED_LIMITS,
        HOME_POSITION_OUT_OF_RANGE,
        NUM_POINTS_EXCEED_MAXIMUM,
        CAL_SENSOR_START_POSITION,
        MAX_LIMIT_ROUTINE_TIMEOUT,
    }
}
