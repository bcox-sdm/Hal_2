using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory.Interfaces
{
    public interface IFactory<T> where T : class
    {
        T Create(string propertiesConfigurationFile, Messenger messenger);
    }
}
