using CommonNet6.Settings;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Monitors;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAgitoProduct
    {

        /// <summary>
        /// AgitoParameters
        /// </summary>
        AgitoSettings AgitoSettings { get; }
        /// <summary>
        /// Contains Alarms monitor items for controllers
        /// </summary>
        List<IControllerAlarm> ControllerAlarmList { get; }
        Version MinFirmwareVersion { get; set; }
        Version MinUserProgramVersion { get; set; }
        /// <summary>
        /// Returns string reporting the extruder registers needed to troubleshoot Essentium Function on Agito Controllers
        /// </summary>
        /// <param name="extruderId"></param>
        /// <returns></returns>
        string ReportExtruderRegisters(int extruderId = 0);
        /// <summary>
        /// Reset the programs running inside the controllers
        /// </summary>
        bool ResetControllerPrograms();
        /// <summary>
        /// Connects to each of the axis on the product, if disconnected
        /// </summary>
        void ConnectAxes();
        /// <summary>
        /// Commutates using the specified method
        /// </summary>
        bool CommutateMainAxes(ComtMode comtMode);  //TODO: Check if possible to combine the two methods 
        bool CommutateMainAxes();
        void StartDataLogging();
        void StopDataLogging();
        void OpenLatestDataLog();
    }
}
