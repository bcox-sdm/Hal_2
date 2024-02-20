using Essentium3D.Agito.Core;

namespace Essentium3D.Hse.Interfaces
{
    public interface IFactory<T> where T : class
    {
        T Create(string propertiesConfigurationFile, Messenger messenger);
    }
}
