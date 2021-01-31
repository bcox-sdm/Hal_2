using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class DualHeadHSE : SingleHeadHSE
    {
        public override void StartCNC()
        {
            X0.SetPositionLimits(X0.InitialConfiguration.MinPositionLimit, MachineParameters.FullBedMaxLimit_X0);
            X1.SetPositionLimits(MachineParameters.FullBedMinLimit_X1, X1.InitialConfiguration.MaxPositionLimit);
            base.StartCNC();
        }
    }
}
