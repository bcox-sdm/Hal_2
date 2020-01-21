using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Abstract;
namespace Essentium3D.Archimedes
{
    public class ArchimedesWrapper
    {

        public SingleHeadHSE product { get;}
        public ArchimedesWrapper(SingleHeadHSE product)
        {
            this.product = product;
        }

        public AxisMethods AxisMethods { get { return AxisMethods.Instance; } }
    }
}
