using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Interfaces
{
    interface IEventHandler : IMonitor
    {
        /// <summary>
        /// Contains the Initial Parameters loaded and Build time
        /// </summary>
        EventParametersType Configuration { get; set; }

        List<HSE_AxisEvent> AxesEvents { get; }
        HSE_Events Events { get; }
        HSE_HALEvents SoftwareEvent { get; }

        event EventHandler<string> NonCriticalEvent;
        event EventHandler<string> CriticalEvent;

        string ReportVendorSpecificError();
        void ClearLatchedErrors();

    }
}
