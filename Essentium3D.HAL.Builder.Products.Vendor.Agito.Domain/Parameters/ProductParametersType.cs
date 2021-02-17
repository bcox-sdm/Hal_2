using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ProductParametersType
    {
        /// <summary>
        /// Wait time after starting Z home to start XY home
        /// </summary>
        public int HomeWaitZ { get; set; }
        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        public int ComputerBufferSize { get;  set; }
        public string DefaultTextEditor { get; set; }
        public int? StreamBufferSize { get; set; }
        public int StatusRefreshPeriod { get; set; }
    }
}
