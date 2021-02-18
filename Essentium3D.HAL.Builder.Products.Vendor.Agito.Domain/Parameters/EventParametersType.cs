using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventParametersType
    {
        public int EventRefreshPeriod { get; set; }
        public int TimeOut_ResetAxis { get; set; }
        public double TimeOut_Desync { get; set; }
    }
}
