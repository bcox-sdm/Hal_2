using Essentium3D.HAL.Builder.Enumerations;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISyncAxesAlarms : IStatus, IAlarmHse
    {
        IStatusItem<bool> IsSynchronized { get; }
        HSE_AxisErrorCodes Z2_Errors { get; }
        HSE_AxisErrorCodes Z3_Errors { get; }
        List<HSE_AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
    }
}
