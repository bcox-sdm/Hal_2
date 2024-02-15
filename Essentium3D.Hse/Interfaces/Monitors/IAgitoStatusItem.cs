using Essentium3D.Agito.Core;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IAgitoStatusItem
    {
        Messenger Messenger { get; }
        string Message { get; }
        int RawValue { get; }
    }
}