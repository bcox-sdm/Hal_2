using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public interface IAgitoStatus
    {
        void FormatData();
        List<AgitoStatusItem> CreateStatusList();

    }
}
