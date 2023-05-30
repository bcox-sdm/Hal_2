using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse280.Enumerations;
using Essentium3D.Hse280.Interfaces;
using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase : HseCommon, IHse280Peripherals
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

        protected Stopwatch _trendStopWatch = new Stopwatch();
        protected Registers registers = new Registers();

        #endregion Members

        #region Constructor

        public HSE280iBase()
        {
            Build();
            _statusSettings = StatusSettings.Load($"{ConfigFilePath}{FileNames.STATUS_PARAMS}");
            _eventSettingsCommon = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}");
            MinFirmwareVersion = Versions.MinFw;
            MinUserProgramVersion = Versions.MinUp;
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

            return sb.ToString();
        }

        // Move to HSEBase as abstract and HSE280iBAse as explicit ALL BELOW this line
        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected override void CheckAlarms()
        {
            TaskEvent Task = null;

            // General Axes Errors
            foreach (IHSEToolAlarms thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisError)
                {
                    if (thAlarm.isAxisCriticalError &&
                        ((DisableEvents & HseEvents.AXES_CRITICAL_ERRORS) == 0))
                    {
                        Task = new TaskEvent(this, AppEvents.HseEvent,
                                             new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.AXES_CRITICAL_ERRORS,
                                             $"ToolHead {thAlarm.ID}",
                                             thAlarm.ReportVendorError()), Task);
                        continue;
                    }
                    if (thAlarm.isAxisNonCriticalError &&
                        ((DisableEvents & HseEvents.AXES_NON_CRITICAL_ERROR) == 0))
                    {
                        Task = new TaskEvent(this, AppEvents.HseEvent,
                                             new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.AXES_NON_CRITICAL_ERROR,
                                                              $"ToolHead {thAlarm.ID}",
                                                              thAlarm.ReportVendorError()), Task);
                    }
                }

                if (thAlarm.HozzleSafety.Value &&
                    ((DisableEvents & HseEvents.HOZZLE_SAFETY_BOARD) == 0))
                    {
                        Task = new TaskEvent(this, AppEvents.HseEvent,
                                             new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.HOZZLE_SAFETY_BOARD,
                                             $"Hozzle {thAlarm.ID}",
                                             "Hozzle Temperature read is out of limits or disconnected"), Task);
                }

                if (_jamTimerStart[(int)thAlarm.ID] == 0)
                {
                    if (thAlarm.JammingCounter.Value > 0)
                        _jamTimerStart[(int)thAlarm.ID] = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                }
                else
                {
                    double currentTime = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                    if ((currentTime - _jamTimerStart[(int)thAlarm.ID]) >= BeastModeSettings.JamTimePeriod)
                    {
                        if ((thAlarm.JammingCounter.Value >= BeastModeSettings.JamCounterThreshold)  &&
                            ((DisableEvents & HseEvents.EXTRUDER_JAM_DETECTION) == 0))
                        {
                            Task = new TaskEvent(this, AppEvents.HseEvent,
                                                 new HseEventArgs(ErrorSeverity.NonCritical, (uint) HseEvents.EXTRUDER_JAM_DETECTION,
                                                 $"Extruder {thAlarm.ID}",
                                                 "Jam Detected"), Task);
                            ((AgitoToolheadAlarms)thAlarm)._jamCounterActivated = true;
                        }
                        //Restart Timer
                        _jamTimerStart[(int)thAlarm.ID] = 0;
                        //Restart Jam Counter On Controller
                        (_toolHeads[(int)thAlarm.ID].Extruder as AgitoExtruder).ResetJamCounter();
                    }
                }
            }

            if (SyncAxesAlarms.isAxisError &&
                ((DisableEvents & HseEvents.SYNC_AXES_ERROR) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SYNC_AXES_ERROR,
                                                      $"{((SyncAxesAlarms.Z2_Errors != AxisErrorCodes.NO_ERROR) ? "" : "Z2 Axis, ")}" +
                                                      $"{((SyncAxesAlarms.Z3_Errors != AxisErrorCodes.NO_ERROR) ? "" : "Z3 Axis")}",
                                                      SyncAxesAlarms.ReportVendorError()), Task);
            }

            if (!SyncAxesAlarms.IsSynchronized.Value &&
                ((DisableEvents & HseEvents.SYNC_AXES_ERROR) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SYNC_AXES_ERROR,
                                     $"Synchronized Axes",
                                     "Synchronization is Disabled"), Task);
            }

            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR &&
                    ((DisableEvents & HseEvents.HOZZLE_SAFETY_BOARD) == 0))
                {
                    Task = new TaskEvent(this, AppEvents.HseEvent,
                                         new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.USER_PROGRAM_ERROR,
                                         $"Controller {controller.ID}",
                                         $"{controller.ControllerErrorCode}"), Task);
                }
                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION &&
                    ((DisableEvents & HseEvents.COMMUNICATION) == 0))
                {
                    Task = new TaskEvent(this, AppEvents.HseEvent,
                                         new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.COMMUNICATION,
                                         $"Controller {controller.ID}",
                                         $"{controller.ControllerErrorCode}"), Task);
                }
            }

            if (VacuumBedStatus.Value && PressureSensorStatus.Value &&
                ((DisableEvents & HseEvents.VACUUM_BED_PRESSURE) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.VACUUM_BED_PRESSURE,
                                                      $"Vacuum Bed",
                                                      "Low Pressure detected on Vacuum Bed"), Task);
            }

            if (CheckEStop() && ((DisableEvents & HseEvents.E_STOP) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.E_STOP,
                                                      "E-Stop", "E-stop has been pressed"), Task);
            }

            if (CheckChamberBoard() &&
                    ((DisableEvents & HseEvents.FUSE_ERROR) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.FUSE_ERROR,
                                     "Chamber Board", "Check High Voltage Fuse on Chamber board"), Task);
            }

            if (CheckSafetySystem() &&
                    ((DisableEvents & HseEvents.SAFETY_SYSTEM) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SAFETY_SYSTEM,
                                                      "Lid or Door", "Lid or Door has been opened"), Task);
            }

            HighVoltageFuseError fuseError = CheckHighVoltageFuseError();
            if (fuseError != HighVoltageFuseError.NO_FUSE_ERROR &&
                    ((DisableEvents & HseEvents.FUSE_ERROR) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.FUSE_ERROR,
                                     $"High Voltage Fuse {fuseError}",
                                     $"Check HV Fuse on {fuseError} "), Task);
            }

            fuseError = CheckMidVoltageFuseError();
            if (fuseError != HighVoltageFuseError.NO_FUSE_ERROR &&
                    ((DisableEvents & HseEvents.FUSE_ERROR) == 0))
            {
                Task = new TaskEvent(this, AppEvents.HseEvent,
                                     new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.FUSE_ERROR,
                                     $"Mid Voltage Fuse {fuseError}",
                                     $"Check Mid Fuse on {fuseError} "), Task);
            }

            if (Task != null)
            {
                CommonEvents.Processor.AddTask(Task);
            }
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
        private HighVoltageFuseError CheckHighVoltageFuseError()
        {
            HighVoltageFuseError fuseError = HighVoltageFuseError.NO_FUSE_ERROR;
            bool isFuseError_Zaxes = true;
            isFuseError_Zaxes &= ((SyncAxesAlarms.Z2_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
            isFuseError_Zaxes &= ((SyncAxesAlarms.Z3_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
            if (isFuseError_Zaxes)
            {
                for (int i = 0; i < ToolHeadAlarmsList.Count; i++)
                {
                    bool isFuseError = isFuseError_Zaxes;
                    isFuseError &= ((ToolHeadAlarmsList[i].X_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                    isFuseError &= ((ToolHeadAlarmsList[i].Y_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                    if ((ToolHeadAlarmsList[i] as IHSEToolAlarms).EnableZMonitor)
                        isFuseError &= ((ToolHeadAlarmsList[i].Z_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                    if (isFuseError)
                        return fuseError | (HighVoltageFuseError)(1 << i);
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
            foreach (IHSEToolAlarms th in ToolHeadAlarmsList)
            {
                isChamberFuse &= ((th.X_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                isChamberFuse &= ((th.Y_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                if (th.EnableZMonitor)
                    isChamberFuse &= ((ToolHeadAlarmsList[0].Z_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
            }
            isChamberFuse &= ((SyncAxesAlarms.Z2_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
            isChamberFuse &= ((SyncAxesAlarms.Z3_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);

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
            foreach (IHSEToolAlarms th in ToolHeadAlarmsList)
            {
                isSafetySystem &= ((th.X_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                isSafetySystem &= ((th.Y_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                if (th.EnableZMonitor)
                    isSafetySystem &= ((th.Z_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                isSafetySystem &= ((th.E_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                isSafetySystem &= ((th.H_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
            }
            isSafetySystem &= ((SyncAxesAlarms.Z2_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
            isSafetySystem &= ((SyncAxesAlarms.Z3_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);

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
            foreach (IHSEToolAlarms th in ToolHeadAlarmsList)
            {
                isEstop &= ((th.X_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.Y_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                if (th.EnableZMonitor)
                    isEstop &= ((th.Z_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.E_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                isEstop &= ((th.H_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
            }
            isEstop &= ((SyncAxesAlarms.Z2_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
            isEstop &= ((SyncAxesAlarms.Z3_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);

            return isEstop;
        }

        /// <summary>
        /// Checks for High Voltage Fuse Error Logic
        /// </summary>
        /// <remarks>
        /// Errors              X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
        /// MID V T0 Fuse	    0	0	1	1	X	X	X   X   X   X   X
        /// MID V T1 Fuse	    X	X	X   X	0	0	1	1	X   X   X
        /// MID V General Fuse	0	0	1	1	0	0	1	1	X   X   X
        /// </remarks>
        private HighVoltageFuseError CheckMidVoltageFuseError()
        {
            HighVoltageFuseError fuseError = HighVoltageFuseError.NO_FUSE_ERROR;
            bool isFuseError_Zaxes = true;
            if (isFuseError_Zaxes)
            {
                for (int i = 0; i < ToolHeadAlarmsList.Count; i++)
                {
                    bool isFuseError = isFuseError_Zaxes;
                    isFuseError &= (((ToolHeadAlarmsList[i] as IHSEToolAlarms).X_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                    isFuseError &= (((ToolHeadAlarmsList[i] as IHSEToolAlarms).Y_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.NO_ERROR);
                    isFuseError &= (((ToolHeadAlarmsList[i] as IHSEToolAlarms).E_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                    isFuseError &= (((ToolHeadAlarmsList[i] as IHSEToolAlarms).H_Errors & AxisErrorCodes.UNDER_VOLTAGE) == AxisErrorCodes.UNDER_VOLTAGE);
                    if (isFuseError)
                        return fuseError | (HighVoltageFuseError)(1 << i);
                }
            }
            return fuseError;
        }

        public override void ClearLatchedErrors()
        {
            base.ClearLatchedErrors();
            ToolHeadAlarmsList.ForEach(t => ((AgitoToolheadAlarms)t)._jamCounterActivated = false);
        }
        #endregion Public

        #endregion Methods
    }
}
