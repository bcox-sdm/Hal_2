using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase : HseBase, IHse280
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members
        protected ManualResetEvent _mreRoutines = new ManualResetEvent(true);
        protected Stopwatch _trendStopWatch = new Stopwatch();
        protected GcodeSegmentStreamer _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;

        #endregion Members

        #region Properties

        public ISyncAxesAlarms SyncAxesAlarms { get; private set; }
        public IPeripheralsAlarms PeripheralsAlarms { get; }


        #endregion Properties

        #region Constructor

        public HSE280iBase()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        // Move to HSEBAse
        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        private void ValidateVersions()
        {
            for (int i = 0; i < ControllerAlarmList.Count; i++)
            {
                Logger.WriteLine($"Checking Controller with IP: {ControllerAlarmList[i].ID} ");
                if (ControllerAlarmList[i].CheckFirmwareVersion() < 0)
                {
                    OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SOFTWARE_ERROR,
                        $"Controller {ControllerAlarmList[i].ID}",
                        $"Firmware needs to be upgraded to " + HSEVersions.MIN_FW_VERSION.ToString()));
                    Logger.WriteLine("Firmware Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckFirmwareVersion() == 0)
                    {
                        Logger.WriteLine("Firmware Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckFirmwareVersion() > 0)
                    {
                        Logger.WriteLine("Firmware Version: Newer than expected");
                    }
                }
                if (ControllerAlarmList[i].CheckUserProgramVersion() < 0)
                {
                    OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SOFTWARE_ERROR,
                        $"Controller {ControllerAlarmList[i].ID}",
                        $"UP version needs to be upgraded to " + HSEVersions.MIN_UP_VERSION.ToString()));
                    Logger.WriteLine("User Program Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckUserProgramVersion() == 0)
                    {
                        Logger.WriteLine("User Program Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckUserProgramVersion() > 0)
                    {
                        Logger.WriteLine("User Program Version: Newer than expected");
                    }
                }
            }
        }
        #endregion Private

        #endregion Methods
    }
}
