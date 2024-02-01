using System;

namespace Essentium3D.Internal.Domain.Enums
{
    [Flags]
    public enum MainState
    {
        UNKNOWN = 0,
        SHUTTING_DOWN   = (1 << 0),
        INITIALIZING    = (1 << 1),
        DISCONNECTED    = (1 << 2),
        CONNECTING      = (1 << 3),
        RECONNECTING    = (1 << 4),
        ENABLING        = (1 << 5),
        COMMUTATING     = (1 << 6),
        HOMING          = (1 << 7),
        JOGGING         = (1 << 8),
        STANDBY         = (1 << 9),
        MAINTENANCE     = (1 << 10),
        CALIBRATING     = (1 << 11),
        PRINTING        = (1 << 12),
        POSTPRINTING    = (1 << 13),
        PAUSING         = (1 << 14),
        PAUSED          = (1 << 15),
        RECOVERING      = (1 << 16),
        RESUMING        = (1 << 17),
        RECOVERING_RUNOUT= (1 << 18),
        PREPARE_TO_PRINTING = (1 << 19),
    }

    public static class PrinterStates
    {
        public const MainState AllStates = unchecked((MainState)0xFFFFFFFF);

        public const MainState OperatingStates = MainState.HOMING | MainState.JOGGING | MainState.STANDBY | MainState.MAINTENANCE |
                                                 MainState.CALIBRATING | MainState.PRINTING | MainState.POSTPRINTING | MainState.PAUSING |
                                                 MainState.PAUSED | MainState.RECOVERING | MainState.RESUMING | MainState.RECOVERING_RUNOUT;

        public const MainState TakeLikePrinting =   MainState.PRINTING | MainState.PREPARE_TO_PRINTING ;
    }
}
