using Common.Events;
using Essentium3D.Hse.Interfaces.Monitors;
using System.Collections.Generic;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    public interface IEventHandling
    {
        List<IToolAlarm> ToolHeadAlarmsList { get; }

        List<IControllerAlarm> ControllerAlarmList { get; }

        string Location { get; set; }

        string EventMessage { get; set; }

        string ReportVendorSpecificError();

        void RaiseHseEvent(HseEventArgs args);
    }
}
