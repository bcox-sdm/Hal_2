using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    public interface IEventHandling
    {
        event EventHandler<HseEventArgs> NonCriticalEvent;

        event EventHandler<HseEventArgs> CriticalEvent;

        List<ITooleadAlarms> ToolHeadAlarmsList { get; }

        List<IControllerAlarm> ControllerAlarmList { get; }

        //EventSettings1 EventSettings { get; set; } // JJF -- Machine specific settings shouldnt be in interface

        Events Events { get; set; }

        Events DisableEvents { get; set; }

        string Location { get; set; }

        string EventMessage { get; set; }

        string ReportVendorSpecificError();

        void OnCriticalErrorEvent(HseEventArgs args);

        void OnNonCriticalErrorEvent(HseEventArgs args);
    }
}
