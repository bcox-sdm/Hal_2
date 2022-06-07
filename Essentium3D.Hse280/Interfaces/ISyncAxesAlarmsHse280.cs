using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Interfaces
{
    public interface ISyncAxesAlarmsHse280 : IStatusHse, IAlarmHse
    {
        IStatusItemHse<bool> IsSynchronized { get; }
        AxisErrorCodes Z2_Errors { get; }
        AxisErrorCodes Z3_Errors { get; }
        List<AxisErrorCodes> AxisList { get; }
        bool isAxisCriticalError { get; }
        bool isAxisNonCriticalError { get; }

        bool isAxisError { get; }
    }
}
