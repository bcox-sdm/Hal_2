using System.ComponentModel;
using System;

namespace Essentium3D.Internal.Domain.Enums
{
    [Flags]
    public enum MainState
    {
        [Description ("Unknown")]
        UNKNOWN = 0,
        [Description("Shutting Down")]
        SHUTTING_DOWN = (1 << 0),
        [Description("Initializing")]
        INITIALIZING    = (1 << 1),
        [Description("Disconnected")]
        DISCONNECTED    = (1 << 2),
        [Description("Connecting")]
        CONNECTING      = (1 << 3),
        RECONNECTING    = (1 << 4),
        ENABLING        = (1 << 5),
        COMMUTATING     = (1 << 6),
        [Description("Homing")]
        HOMING          = (1 << 7),
        JOGGING         = (1 << 8),
        [Description("Standby")]
        STANDBY         = (1 << 9),
        [Description("Maintenance")]
        MAINTENANCE     = (1 << 10),
        [Description("Calibrating")]
        CALIBRATING     = (1 << 11),
        [Description("Printing")]
        PRINTING        = (1 << 12),
        POSTPRINTING    = (1 << 13),
        [Description("Pausing")]
        PAUSING         = (1 << 14),
        [Description("Paused")]
        PAUSED          = (1 << 15),
        [Description("Recovering")]
        RECOVERING      = (1 << 16),
        [Description("Resuming")]
        RESUMING        = (1 << 17),
        RECOVERING_RUNOUT= (1 << 18),
        PREPARING_TO_PRINT = (1 << 19),
    }

    public static class PrinterStates
    {
        public const MainState AllStates = unchecked((MainState)0xFFFFFFFF);

        public const MainState OperatingStates = MainState.HOMING | MainState.JOGGING | MainState.STANDBY | MainState.MAINTENANCE |
                                                 MainState.CALIBRATING | MainState.PRINTING | MainState.POSTPRINTING | MainState.PAUSING |
                                                 MainState.PAUSED | MainState.RECOVERING | MainState.RESUMING | MainState.RECOVERING_RUNOUT;

        public const MainState TakeLikePrinting =   MainState.PRINTING | MainState.PREPARING_TO_PRINT ;
    }
}
