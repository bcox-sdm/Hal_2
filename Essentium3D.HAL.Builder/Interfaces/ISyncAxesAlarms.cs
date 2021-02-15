using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISyncAxesAlarms : IStatus , IAlarm
    {
        IStatusItem<bool> IsSynchronized { get; }
        HSE_AxisErrorCodes Z2_Errors { get; }
        HSE_AxisErrorCodes Z3_Errors { get; }
    }
}
