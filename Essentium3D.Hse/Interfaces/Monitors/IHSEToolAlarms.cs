using CommonNet6.Interfaces;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IHSEToolAlarms : IToolAlarm
    {
        AxisErrorCodes E_Errors { get; }
        AxisErrorCodes H_Errors { get; }
        IStatusItem<bool> HozzleSafety { get; }
        bool EnableZMonitor { get; }
        IStatusItem<int> JammingCounter { get; }
        bool IsJammed { get; }
    }
}
