using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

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
        bool AxisError { get; }
        bool EnableZMonitor { get; }
    }
}
