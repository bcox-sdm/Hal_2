using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        public override void StartCNC()
        {
            //TODO Need an XML configuration value for 150 and 750
            ToolHeads[1].X.SetPositionLimits(150, ToolHeads[1].X.InitialConfiguration.MaxPositionLimit);
            ToolHeads[0].X.SetPositionLimits(ToolHeads[0].X.InitialConfiguration.MinPositionLimit, 750);
            base.StartCNC();
        }
    }
}
