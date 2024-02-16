using System;

namespace Common.Events
{
    [Flags]
    public enum HseEvents
    {
        NO_EVENT = (1 << 0),
        USER_ABORT = (1 << 1),
        E_STOP = (1 << 2),
        SAFETY_SYSTEM = (1 << 3),
        FUSE_ERROR = (1 << 4),
        HOZZLE_SAFETY_BOARD = (1 << 5),
        ABL_TOUCH_SENSOR = (1 << 6),
        ABL_ITERATIONS = (1 << 7),
        COMMUNICATION = (1 << 8),
        VACUUM_BED_PRESSURE = (1 << 9),
        AXES_CRITICAL_ERRORS = (1 << 10),
        AXES_NON_CRITICAL_ERROR = (1 << 11),
        SOFTWARE_ERROR = (1 << 12),
        SYNC_AXES_ERROR = (1 << 13),
        USER_PROGRAM_ERROR = (1 << 14),
        EXTRUDER_CURRENT_SATURATION = (1 << 15),
        EXTRUDER_JAM_DETECTION = (1 << 16),
        HOME_ERROR = (1 << 17),
        TOUCHSENSOR_ERROR = (1 << 18),
        AMPLIFIER_OVERHEAT = (1 << 19),
        AXES_CALIBRATION_ERROR = (1 << 20),
        FILAMENT_RUNOUT = (1 << 21),
        FILAMENT_LOAD_TIMEOUT = (1 << 22),
        FILAMENT_UNLOAD_TIMEOUT = (1 << 23),
        THERMAL_RUNAWAY = (1 << 24),
        SMARTFEEDER_TORQUE_ERROR = (1 << 25),
        CANISTER_OPEN = (1 << 26),
        FILAMENT_LOAD_ERROR = (1 << 27),
        FILAMENT_UNLOAD_ERROR = (1 << 28),
        ROUTINE_ERROR = (1 << 29),
        VERSION_ERROR = (1 << 30),
    }
}
