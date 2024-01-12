using Common.Events;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IToolAlarm : IStatus, IAlarm
    {
        int ID { get; }
        ModelNames ModelName { get; }
        AxisErrorCodes X_Errors { get; }
        AxisErrorCodes Y_Errors { get; }
        AxisErrorCodes Z_Errors { get; }
        List<AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }
    }
}
