using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;
namespace Essentium3D.HAL.Builder.Factory.Interfaces
{
    public interface IFactory<T> where T : class
    {
        T Create(string propertiesConfigurationFile, Messenger messenger);
    }
}
