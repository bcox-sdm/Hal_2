using Essentium3D.Agito.Core;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAgitoStatusItemBaseHse
    {
        Messenger Messenger { get; }
        string Message { get; }
    }
}