namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ICNCStatus : IStatus
    {
        IStatusItem<bool> IsPrinting { get; }

        IStatusItem<double> FeedRate { get; }

        IStatusItem<int> FeedRateOverride { get; }

        IStatusItem<int> InMotionId { get; }

        IStatusItem<int> LastInBufferId { get;  }

        IStatusItem<double> Progress { get; }

        IStatusItem<int> FIFO_Involved_Axes { get; }
    }
}
