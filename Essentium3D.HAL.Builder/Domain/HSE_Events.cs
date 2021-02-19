using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain
{
    /// <summary>
    /// Contains the common errors of an HSE
    /// </summary>
    [Flags]
    public enum HSE_Events
    {

        NO_EVENT = 0,
        USER_ABORT = 1 << 0,
        E_STOP = 1 << 1,
        SAFETY_SYSTEM = 1 << 2,
        FUSE_ERROR = 1 << 3,
        HOZZLE_SAFETY_BOARD = 1 << 4,
        ABL_TOUCH_SENSOR = 1 << 5,
        ABL_ITERATIONS = 1 << 6,
        COMMUNICATION = 1 << 7,
        VACUUM_BED_PRESSURE = 1 << 8,
        AXES_ERRORS = 1 << 9,
        SOFTWARE_ERROR = 1 << 10,
        SYNC_AXES_ERROR = 1 << 11,
        USER_PROGRAM_ERROR = 1 << 12,
        CRITICAL_EVENT = E_STOP| SAFETY_SYSTEM | FUSE_ERROR | SYNC_AXES_ERROR | USER_PROGRAM_ERROR,
        NON_CRICITAL_EVENT = VACUUM_BED_PRESSURE | AXES_ERRORS |HOZZLE_SAFETY_BOARD
    }
}
