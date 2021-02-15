using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHAL_EventHandler : IMonitor
    {
        /// <summary>
        /// Contains the Initial Parameters loaded and Build time
        /// </summary>
        EventParametersType Configuration { get; set; }
        HSE_Events Events { get; }
        List<IToolHeadAlarms> ToolHeadAlarmsList { get; } 
        List<IControllerAlarm> ControllerAlarmList { get; }
        ISyncAxesAlarms SyncAxesAlarms { get; }
        IPeripheralsAlarms PeripheralsAlarms { get;}

        // Trigger Events
        event EventHandler<string> NonCriticalEvent;
        event EventHandler<string> CriticalEvent;

        // TODO: Check if needed
        string ReportVendorSpecificError();
        void ClearLatchedErrors();

    }
}
