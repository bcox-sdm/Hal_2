using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IToolHeadAlarms : IStatus, IAlarm
    {
        HSE_ToolHeadID ID { get; }
        HSE_AxisErrorCodes X_Errors { get; }
        HSE_AxisErrorCodes Y_Errors { get; }
        HSE_AxisErrorCodes Z_Errors { get; }
        HSE_AxisErrorCodes E_Errors { get; }
        HSE_AxisErrorCodes H_Errors { get; }
        IStatusItem<bool> HozzleSafety { get; }
        List<HSE_AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
        bool EnableZMonitor { get; }

        IStatusItem<int> JammingCounter { get; }
        bool isJammed { get; }
    }
}
