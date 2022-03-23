using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAgitoStatusItemBase
    {
        Messenger Messenger { get; }
        string Message { get; }
    }
}