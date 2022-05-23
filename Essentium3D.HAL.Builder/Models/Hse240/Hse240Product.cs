using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Controllers;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Support.Models;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class Hse240Product : Hse240, IAgitoProductHse
    {
        #region Description

        /*
         * Developer:
         * 
         *  Hse240Product   - Represents the highest level object. Represents the entire functionality and behavior of the product. (Arguably rename to Hse240)
         *                    For example, we could have a product line with slight variations of the Hse240, but most functionality is the same. (Ex Hse240A, Hse240B, etc)
         *                  
         *  Hse240          - Represents intermediate level object. Implements most of the behavior, but leaves some top level functionality for derrived class (Arguably rename to Hse240Product). 
         *                    For example, we could have a product line with slight variations of the Hse240, but most functionality is the same. (Ex Hse240A, Hse240B, etc)
         *  
         *  Hse240Base      - Represents the most basic functionality and behavior of the prodcut. 
         *  HseCommon       - Represents common FDM behavior
         *  HseBase         - Represents the most basic FDM behaviors
         *  HseProduct      - Represents a basic FDM robot
         *  ProductBase     - Represents the most basic FDM robot. 
         */

        #endregion Description

        #region Properties

        private DryerFanController DryerFan { get; set; }

        #endregion Properties

        #region Constructor

        public Hse240Product()
        {
            // JJF -- Remove after using 240 to test. 
            // DryerFan = CreateDryerFan().Start();
        }

        private DryerFanController CreateDryerFan()
        {
            var production = new Cycle(new PeriodHigh(2500), new PeriodLow(10000), name: "Production");
            var purge = new Cycle(new PeriodHigh(30000), new PeriodLow(10000), 1, "Purge");
            var axis = default(Axis); // DataManager.Instance.Controllers[0].AxesList[0];
            var axisId = 0;

            var settings = new DryerFanSettings280()
            {
                DigitalProfiles = new Dictionary<int, Cycle>() { [0] = purge, [1] = production },
                File = $@"{ConfigFilePath}\Flaggs\DryerFanSettings.json",
                DigitalOutput = new DigitalOutput(axis, axisId),
                Interval = TimeSpan.FromMilliseconds(10),
            };

            return new DryerFanController(settings);
        }

        #endregion Constructor

        #region Methods

        #region Public

        public void CommutateMainAxes(ComtMode comtMode)
        {
            DisableEvents |= HSE_Events.AXES_NON_CRITICAL_ERROR;

            AgitoToolHeadAlarms thAlarm0 = (AgitoToolHeadAlarms)ToolHeadAlarmsList[0];

            if (thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) && thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                return; // Do not commutate if not needed.

            // Only need to do for T0 because T1 shares the same xy axes. 
            if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE)) 
            {
                T0._x.CommutationMode = comtMode;
                T0._x.StartCommutation();
            }
            if(!thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
            {
                T0._y.CommutationMode = comtMode;
                T0._y.StartCommutation();
            }


            Logger.WriteLine("Commutating XY Axes.");

            while (T0.IsCommutating)
            {
                Thread.Sleep(500);
                Logger.WriteLine("Waiting for Commutation.");
            }

            DisableEvents &= ~HSE_Events.AXES_NON_CRITICAL_ERROR;
        }

        public void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            axes.AddRange(Controller101Axes);

            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }

        public void ResetControllerPrograms()
        {
            Controller101.UPManager.HaltAll();
            Controller101.UPManager.ResetAll();
            Controller101.UPManager.RunMainTask();

            while (Controller101.UPManager.ProgStat[1] == Agito.Domain.ThreadState.Halted)
            {
                Thread.Sleep(500);
            }
        }

        public void StartRefreshData(int refreshRate = 0)
        {
            _statusMonitor.Start();
            _alarmsMonitor.Start();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopRefreshData()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
        }

        #endregion Public

        #endregion Methods
    }
}