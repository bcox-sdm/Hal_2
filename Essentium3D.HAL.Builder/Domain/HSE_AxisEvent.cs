using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain
{
    public class HSE_AxisEvent
    {
        /// <summary>
        /// Contains the ID of axis reporting the event
        /// </summary>
        public string CNCName { get; internal set; }
        /// <summary>
        /// Contains the reported events by the Axis
        /// </summary>
        public HSE_AxisErrorCodes EventCode { get; internal set; }
        /// <summary>
        /// Vendor Code
        /// </summary>
        public int VendorError { get; internal set; }
    }
}
