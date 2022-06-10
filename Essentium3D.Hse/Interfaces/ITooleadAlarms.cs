using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface ITooleadAlarms : IStatus, IAlarm
    {
        ToolHeadId ID { get; }
        AxisErrorCodes X_Errors { get; }
        AxisErrorCodes Y_Errors { get; }
        AxisErrorCodes Z_Errors { get; }
        AxisErrorCodes E_Errors { get; }
        AxisErrorCodes H_Errors { get; }
        IStatusItem<bool> HozzleSafety { get; }
        List<AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
        bool EnableZMonitor { get; }

        IStatusItem<int> JammingCounter { get; }
        bool isJammed { get; }
    }
}
