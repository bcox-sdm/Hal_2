namespace Essentium3D.Hse.Interfaces
{
    public interface ICNCStatusHse : IStatusHse
    {
        IStatusItemHse<bool> IsPrinting { get; }

        IStatusItemHse<double> FeedRate { get; }

        IStatusItemHse<int> FeedRateOverride { get; }

        IStatusItemHse<int> InMotionId { get; }

        IStatusItemHse<int> LastInBufferId { get; }

        IStatusItemHse<double> Progress { get; }

        IStatusItemHse<int> FIFOInvolvedAxes { get; }
    }
}
