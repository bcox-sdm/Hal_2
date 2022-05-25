using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolHeadAlarmsHse : IStatusHse, IAlarmHse
    {
        HSE_ToolHeadID ID { get; }
        HSE_AxisErrorCodes X_Errors { get; }
        HSE_AxisErrorCodes Y_Errors { get; }
        HSE_AxisErrorCodes Z_Errors { get; }
        HSE_AxisErrorCodes E_Errors { get; }
        HSE_AxisErrorCodes H_Errors { get; }
        IStatusItemHse<bool> HozzleSafety { get; }
        List<HSE_AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
        bool EnableZMonitor { get; }

        IStatusItemHse<int> JammingCounter { get; }
        bool isJammed { get; }
    }
}
