using System;

namespace Essentium3D.Hse.Enumerations
{
    /// <summary>
    /// Contains the common errors of an HSE
    /// </summary>
    [Flags]
    public enum Events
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
        AXES_CRITICAL_ERRORS = 1 << 9,
        AXES_NON_CRITICAL_ERROR = 1 << 10,
        SOFTWARE_ERROR = 1 << 11,
        SYNC_AXES_ERROR = 1 << 12,
        USER_PROGRAM_ERROR = 1 << 13,
        EXTRUDER_CURRENT_SATURATION = 1 << 14,
        EXTRUDER_JAM_DETECTION = 1 << 15,
        HOME_ERROR = 1 << 16,
        TOUCHSENSOR_ERROR = 1 << 17,
        AMPLIFIER_OVERHEAT = 1 << 18,
        AXES_CALIBRATION_ERROR = 1 << 19,
        FILAMENT_RUNOUT = 1 << 20,
        FILAMENT_LOAD_TIMEOUT = 1 << 21,
        FILAMENT_UNLOAD_TIMEOUT = 1 << 22,
        CRITICAL_EVENT = E_STOP | SAFETY_SYSTEM | FUSE_ERROR | HOZZLE_SAFETY_BOARD | COMMUNICATION | AXES_CRITICAL_ERRORS | SYNC_AXES_ERROR | USER_PROGRAM_ERROR | TOUCHSENSOR_ERROR | AXES_CALIBRATION_ERROR,
        NON_CRICITAL_EVENT = ~NO_EVENT & ~CRITICAL_EVENT
    }
}
