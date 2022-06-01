using Essentium3D.HAL.Enumerations;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolHeadAlarmsHse : IStatusHse, IAlarmHse
    {
        HSE_ToolHeadID ID { get; }
        AxisErrorCodes X_Errors { get; }
        AxisErrorCodes Y_Errors { get; }
        AxisErrorCodes Z_Errors { get; }
        AxisErrorCodes E_Errors { get; }
        AxisErrorCodes H_Errors { get; }
        IStatusItemHse<bool> HozzleSafety { get; }
        List<AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
        bool EnableZMonitor { get; }

        IStatusItemHse<int> JammingCounter { get; }
        bool isJammed { get; }
    }
}
