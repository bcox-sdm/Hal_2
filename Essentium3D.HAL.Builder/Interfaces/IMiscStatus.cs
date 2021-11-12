using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IMiscStatus : IStatus, IIoStatus
    {
        IStatusItem<bool> MCodeBedRequest { get; }

        IStatusItem<int> MCodeBedSetPoint { get; }

        IStatusItem<bool> MCodeIR1Request { get; }

        IStatusItem<int> MCodeIR1SetPoint { get; }

        IStatusItem<bool> MCodeIR2Request { get; }

        IStatusItem<int> MCodeIR2SetPoint { get; }

        IStatusItem<bool> MCodeFFRequest { get; }

        IStatusItem<int> MCodeFFSetPoint { get; }

        IStatusItem<int> MCodeFFPotSetPoint { get; }

        IStatusItem<LoggerState> LoggerState { get; }
    }
}