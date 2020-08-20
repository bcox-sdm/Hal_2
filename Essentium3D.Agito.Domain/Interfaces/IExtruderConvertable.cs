

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IExtruderConvertable : IAxisConvertable
    {
        Register CncKValue { get; set; }
        Register CncMotionMode { get; set; }
        Register CncRatio { get; set; }
        Register CncSpeed { get; set; }
        Register CncSynchronizationEnabled { get; set; }
        Register CncTarget { get; set; }

    }
}