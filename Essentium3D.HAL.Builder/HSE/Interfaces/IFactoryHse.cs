using Essentium3D.Agito.Core;

namespace Essentium3D.Hse.Interfaces
{
    public interface IFactoryHse<T> where T : class
    {
        T Create(string propertiesConfigurationFile, Messenger messenger);
    }
}
