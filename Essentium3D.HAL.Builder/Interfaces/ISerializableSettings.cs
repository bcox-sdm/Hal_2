using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISerializableSettings
    {
        void Save(string fileName);
    }
}
