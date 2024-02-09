using CommonNet6.Interfaces;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Monitors;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Interfaces
{
    public interface ISyncAxesAlarms : IStatus, IAlarm
    {
        IStatusItem<bool> IsSynchronized { get; }
        AxisErrorCodes Z2_Errors { get; }
        AxisErrorCodes Z3_Errors { get; }
        List<AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
    }
}
