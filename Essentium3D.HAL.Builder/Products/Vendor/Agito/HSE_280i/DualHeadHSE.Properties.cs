using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {

        public AgitoMainAxis X1, Y1; // gantry and head 
        public AgitoExtruder E1;
        public AgitoHeater H1;
        public AgitoToolhead T1;


    }
}
