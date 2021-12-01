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
using System.Text;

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
        public override string ReportVendorSpecificError()
        {
            var sb = new StringBuilder();

            ToolHeadAlarmsList.ForEach(t => sb.Append(t.ReportVendorError()));
            ControllerAlarmList.ForEach(c => sb.Append(c.ReportVendorError()));

            sb.Append(SyncAxesAlarms.ReportVendorError());
            sb.Append(PeripheralsAlarms.ReportVendorError());

            return sb.ToString();
        }
    
        // Move to HSEBase as abstract and HSE280iBAse as explicit ALL BELOW this line
        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected override void CheckAlarms()
        {
            StringBuilder sbMessage = new StringBuilder();

            // General Axes Errors
            foreach (IToolHeadAlarms thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisError)
                {
                    if (thAlarm.isAxisCriticalError)
                    {

                        Events |= HSE_Events.AXES_CRITICAL_ERRORS;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                        continue;
                    }
                    if (thAlarm.isAxisNonCriticalError)
                    {

                        Events |= HSE_Events.AXES_NON_CRITICAL_ERROR;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                    }
                }

                if (((thAlarm as AgitoToolHeadAlarms).StatRegE.Value & StatReg.SATURATION_HI_WARNING) == StatReg.SATURATION_HI_WARNING)
                {
                    Events |= HSE_Events.EXTRUDER_CURRENT_SATURATION;
                    Location = $"ToolHead {thAlarm.ID}.Extruder ";
                    sbMessage.AppendLine($"Current is limited due saturation");
                }

                if (thAlarm.HozzleSafety.Value)
                {
                    Events |= HSE_Events.HOZZLE_SAFETY_BOARD;
                    StringBuilder sb = new StringBuilder();
                    sb.Append($"Hozzle {thAlarm.ID}");
                    Location = sb.ToString();
                    sbMessage.AppendLine("Hozzle Temperature read is out of limits or disconnected");
                }

                if (_jamTimerStart[(int)thAlarm.ID] == 0)
                {
                    if (thAlarm.JammingCounter.Value > 0)
                        _jamTimerStart[(int)thAlarm.ID] = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                }
                else
                {
                    double currentTime = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                    if ((currentTime - _jamTimerStart[(int)thAlarm.ID]) >= BeastModeParameters.JamTimePeriod)
                    {
                        if (thAlarm.JammingCounter.Value >= BeastModeParameters.JamCounterThreshold)
                        {
                            Events |= HSE_Events.EXTRUDER_JAM_DETECTION;
                            StringBuilder sb = new StringBuilder();
                            sb.Append($"Extruder {thAlarm.ID}");
                            Location = sb.ToString();
                            ((AgitoToolHeadAlarms)thAlarm)._jamCounterActivated = true;
                            sbMessage.AppendLine("Jam Detected");
                        }
                        //Restart Timer
                        _jamTimerStart[(int)thAlarm.ID] = 0;
                        //Restart Jam Counter On Controller
                        _toolHeads[(int)thAlarm.ID]._extruder.ResetJamCounter();
                    }
                }
            }

            if (SyncAxesAlarms.isAxisError)
            {
                Events |= HSE_Events.SYNC_AXES_ERROR;
                Location = $"{((SyncAxesAlarms.Z2_Errors != HSE_AxisErrorCodes.NO_ERROR) ? "" : "Z2 Axis, ")}" +
                    $"{((SyncAxesAlarms.Z3_Errors != HSE_AxisErrorCodes.NO_ERROR) ? "" : "Z3 Axis")}";
                sbMessage.AppendLine(SyncAxesAlarms.ReportVendorError());
            }

            if (!SyncAxesAlarms.IsSynchronized.Value)
            {
                Events |= HSE_Events.SYNC_AXES_ERROR;
                Location = $"Synchronized Axes";
                sbMessage.AppendLine("Synchronization is Disabled");
            }

            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == HSE_ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    Events |= HSE_Events.USER_PROGRAM_ERROR;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
                if (controller.ControllerErrorCode == HSE_ControllerErrorCodes.DISCONNECTION)
                {
                    Events |= HSE_Events.COMMUNICATION;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
            }

            if (PeripheralsAlarms.VacuumBed.Value && PeripheralsAlarms.PressureSensor.Value)
            {
                Events |= HSE_Events.VACUUM_BED_PRESSURE;
                Location = $"Vacuum Bed";
                sbMessage.AppendLine("Low Pressure detected on Vacuum Bed");
            }


            if (CheckEStop())
            {
                Events |= HSE_Events.E_STOP;
                Location = "E-Stop";
                sbMessage.AppendLine("E-stop has been pressed");
            }
            if (CheckChamberBoard())
            {
                Events |= HSE_Events.FUSE_ERROR;
                Location = "Chamber Board";
                sbMessage.AppendLine("Check High Voltage Fuse on Chamber board");
            }

            if (CheckSafetySystem())
            {
                Events |= HSE_Events.SAFETY_SYSTEM;
                Location = "Lid or Door";
                sbMessage.AppendLine("Lid or Door has been opened");
            }

            FuseError fuseError = CheckHighVoltageFuseError();
            if (fuseError != FuseError.NO_FUSE_ERROR)
            {
                Events |= HSE_Events.FUSE_ERROR;
                Location = $"High Voltage Fuse {fuseError}";
                sbMessage.AppendLine($"Check HV Fuse on {fuseError} ");
            }

            fuseError = CheckMidVoltageFuseError();
            if (fuseError != FuseError.NO_FUSE_ERROR)
            {
                Events |= HSE_Events.FUSE_ERROR;
                Location = $"Mid Voltage Fuse {fuseError}";
                sbMessage.AppendLine($"Check Mid Fuse on {fuseError} ");
            }

            EventMessage = sbMessage.ToString();
            // Filted DisabledEvents
            Events &= ~DisableEvents;

            // Trigger Events
            ClassifyEventAndExecute(Events,
                () => { OnCriticalErrorEvent(new HAL_EventArgs(Events, Location, EventMessage)); },
                () => { OnNonCriticalErrorEvent(new HAL_EventArgs(Events, Location, EventMessage)); });
        }

        /// <summary>
        /// Checks for High Voltage Fuse Error Logic
        /// </summary>
        /// <remarks>
        /// Undervoltage Errors:
        /// 
        /// NOT RELEVANT    X
        /// UnderVoltage	1
        /// Normal	        0
        /// 
        /// Errors                 X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// HIGH V T0 Fuse	        1	1	X   X   X   X   X   X	0	0	0
        /// HIGH V T1 Fuse          X   X   X   X	1	1	X   X	0	0	0
        /// HIGH V General Fuse	1	1	0	0	1	1	0	0	0	0	0   0
        /// </remarks>
        private FuseError CheckHighVoltageFuseError()
        {
            FuseError fuseError = FuseError.NO_FUSE_ERROR;
            bool isFuseError_Zaxes = true;
            isFuseError_Zaxes &= ((SyncAxesAlarms.Z2_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
            isFuseError_Zaxes &= ((SyncAxesAlarms.Z3_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
            if (isFuseError_Zaxes)
            {
                for (int i = 0; i < ToolHeadAlarmsList.Count; i++)
                {
                    bool isFuseError = isFuseError_Zaxes;
                    isFuseError &= ((ToolHeadAlarmsList[i].X_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                    isFuseError &= ((ToolHeadAlarmsList[i].Y_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                    if (ToolHeadAlarmsList[i].EnableZMonitor)
                        isFuseError &= ((ToolHeadAlarmsList[i].Z_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                    if (isFuseError)
                        return fuseError | (FuseError)(1 << i);
                }
            }
            return fuseError;
        }

        /// <summary>
        /// Check for Chamber Board Fuse Error
        /// </summary>
        /// <remarks>
        /// Errors             X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// Chamber Fuse	    0	0	X   X	0	0	X   X	1	1	1
        /// </remarks>
        private bool CheckChamberBoard()
        {
            bool isChamberFuse = true;
            foreach (IToolHeadAlarms th in ToolHeadAlarmsList)
            {
                isChamberFuse &= ((th.X_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                isChamberFuse &= ((th.Y_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                if (th.EnableZMonitor)
                    isChamberFuse &= ((ToolHeadAlarmsList[0].Z_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
            }
            isChamberFuse &= ((SyncAxesAlarms.Z2_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
            isChamberFuse &= ((SyncAxesAlarms.Z3_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);

            return isChamberFuse;

        }

        /// <summary>
        /// Check for Safety System error based on Voltage Errors
        /// </summary>
        /// <remarks>
        /// Errors              X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// Safety system	    1	1	0	0	1	1	0	0	1	1	1
        /// </remarks>
        private bool CheckSafetySystem()
        {
            bool isSafetySystem = true;
            foreach (IToolHeadAlarms th in ToolHeadAlarmsList)
            {
                isSafetySystem &= ((th.X_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                isSafetySystem &= ((th.Y_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                if (th.EnableZMonitor)
                    isSafetySystem &= ((th.Z_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                isSafetySystem &= ((th.E_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                isSafetySystem &= ((th.H_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
            }
            isSafetySystem &= ((SyncAxesAlarms.Z2_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
            isSafetySystem &= ((SyncAxesAlarms.Z3_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);

            return isSafetySystem;
        }

        /// <summary>
        /// Check E Stop error based on Voltage Errors
        /// </summary>
        /// <remarks>
        /// Errors     X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// Estop	    1   1	1	1	1	1	1	1	1	1	1
        /// </remarks>
        private bool CheckEStop()
        {
            bool isEstop = true;
            foreach (var th in ToolHeadAlarmsList)
            {
                isEstop &= ((th.X_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.Y_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                if (th.EnableZMonitor)
                    isEstop &= ((th.Z_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.E_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.H_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
            }
            isEstop &= ((SyncAxesAlarms.Z2_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
            isEstop &= ((SyncAxesAlarms.Z3_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);

            return isEstop;
        }

        //     Errors              X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        //     MID V T0 Fuse	    0	0	1	1	X	X	X   X   X   X   X
        //     MID V T1 Fuse	    X	X	X   X	0	0	1	1	X   X   X
        //     MID V General Fuse	0	0	1	1	0	0	1	1	X   X   X

        /// <summary>
        /// Checks for High Voltage Fuse Error Logic
        /// </summary>
        /// <remarks>
        /// Errors              X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// MID V T0 Fuse	    0	0	1	1	X	X	X   X   X   X   X
        /// MID V T1 Fuse	    X	X	X   X	0	0	1	1	X   X   X
        /// MID V General Fuse	0	0	1	1	0	0	1	1	X   X   X
        /// </remarks>
        private FuseError CheckMidVoltageFuseError()
        {
            FuseError fuseError = FuseError.NO_FUSE_ERROR;
            bool isFuseError_Zaxes = true;
            if (isFuseError_Zaxes)
            {
                for (int i = 0; i < ToolHeadAlarmsList.Count; i++)
                {
                    bool isFuseError = isFuseError_Zaxes;
                    isFuseError &= ((ToolHeadAlarmsList[i].X_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                    isFuseError &= ((ToolHeadAlarmsList[i].Y_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.NO_ERROR);
                    isFuseError &= ((ToolHeadAlarmsList[i].E_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                    isFuseError &= ((ToolHeadAlarmsList[i].H_Errors & HSE_AxisErrorCodes.UNDER_VOLTAGE) == HSE_AxisErrorCodes.UNDER_VOLTAGE);
                    if (isFuseError)
                        return fuseError | (FuseError)(1 << i);
                }
            }
            return fuseError;
        }

        #endregion Public

        #endregion Methods
    }
}
