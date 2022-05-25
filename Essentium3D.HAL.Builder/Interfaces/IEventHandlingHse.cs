using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    public interface IEventHandlingHse
    {
        event EventHandler<HAL_EventArgs> NonCriticalEvent;

        event EventHandler<HAL_EventArgs> CriticalEvent;

        List<IToolHeadAlarmsHse> ToolHeadAlarmsList { get; }

        List<IControllerAlarmHse> ControllerAlarmList { get; }

        //EventSettings1 EventSettings { get; set; } // JJF -- Machine specific settings shouldnt be in interface

        HSE_Events Events { get; set; }

        HSE_Events DisableEvents { get; set; }

        string Location { get; set; }

        string EventMessage { get; set; }

        string ReportVendorSpecificError();

        void OnCriticalErrorEvent(HAL_EventArgs args);

        void OnNonCriticalErrorEvent(HAL_EventArgs args);
    }
}
