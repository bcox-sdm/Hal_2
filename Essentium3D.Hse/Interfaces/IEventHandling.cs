using CommonApp;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    public interface IEventHandling
    {
        List<IToolAlarm> ToolHeadAlarmsList { get; }

        List<IControllerAlarm> ControllerAlarmList { get; }

        HseEvents DisableEvents { get; set; }

        string Location { get; set; }

        string EventMessage { get; set; }

        string ReportVendorSpecificError();

        void RaiseHseEvent(HseEventArgs args);
    }
}
