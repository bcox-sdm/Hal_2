using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Builder.Settings;

using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHAL_EventHandler : IMonitor
    {
        /// <summary>
        /// Contains the Initial Parameters loaded and Build time
        /// </summary>
        EventSettingsCommon Configuration { get; set; }
        HSE_Events Events { get; }
        string Location { get; }
        string EventMessage { get; }
        HSE_Events DisableEvents { get; set; }
        List<IToolHeadAlarms> ToolHeadAlarmsList { get; }
        List<IControllerAlarmHse> ControllerAlarmList { get; }
        ISyncAxesAlarms SyncAxesAlarms { get; }
        IPeripheralsAlarms PeripheralsAlarms { get; }

        // Trigger Events
        event EventHandler<HAL_EventArgs> NonCriticalEvent;

        event EventHandler<HAL_EventArgs> CriticalEvent;

        /// <summary>
        /// Check if expected versions match current version on controllers
        /// </summary>
        void ValidateVersions();
        string ReportVendorSpecificError();
        void ClearLatchedErrors();
    }
}
