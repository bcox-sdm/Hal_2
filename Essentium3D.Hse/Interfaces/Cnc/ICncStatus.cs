using CommonNet6.Interfaces;
using Essentium3D.Hse.Interfaces.Monitors;

namespace Essentium3D.Hse.Interfaces.Cnc
{
    public interface ICncStatus : IStatus
    {
        IStatusItem<bool> IsPrinting { get; }

        IStatusItem<double> FeedRate { get; }

        IStatusItem<int> FeedRateOverride { get; }

        IStatusItem<int> InMotionId { get; }

        IStatusItem<int> LastInBufferId { get; }

        IStatusItem<double> Progress { get; }

        IStatusItem<int> FIFOInvolvedAxes { get; }
    }
}
