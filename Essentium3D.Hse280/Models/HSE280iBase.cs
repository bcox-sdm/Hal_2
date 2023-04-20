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
            StringBuilder sbMessage = new StringBuilder();

            // General Axes Errors
            foreach (IHSEToolAlarms thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisError)
                {
                    if (thAlarm.isAxisCriticalError)
                    {

                        HseEvents |= HseEvents.AXES_CRITICAL_ERRORS;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                        continue;
                    }
                    if (thAlarm.isAxisNonCriticalError)
                    {

                        HseEvents |= HseEvents.AXES_NON_CRITICAL_ERROR;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                    }
                }

                if (thAlarm.HozzleSafety.Value)
                {
                    HseEvents |= HseEvents.HOZZLE_SAFETY_BOARD;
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
                    if ((currentTime - _jamTimerStart[(int)thAlarm.ID]) >= BeastModeSettings.JamTimePeriod)
                    {
                        if (thAlarm.JammingCounter.Value >= BeastModeSettings.JamCounterThreshold)
                        {
                            HseEvents |= HseEvents.EXTRUDER_JAM_DETECTION;
                            StringBuilder sb = new StringBuilder();
                            sb.Append($"Extruder {thAlarm.ID}");
                            Location = sb.ToString();
                            ((AgitoToolheadAlarms)thAlarm)._jamCounterActivated = true;
                            sbMessage.AppendLine("Jam Detected");
                        }
                        //Restart Timer
                        _jamTimerStart[(int)thAlarm.ID] = 0;
                        //Restart Jam Counter On Controller
                        (_toolHeads[(int)thAlarm.ID].Extruder as AgitoExtruder).ResetJamCounter();
                    }
                }
            }

            if (SyncAxesAlarms.isAxisError)
            {
                HseEvents |= HseEvents.SYNC_AXES_ERROR;
                Location = $"{((SyncAxesAlarms.Z2_Errors != AxisErrorCodes.NO_ERROR) ? "" : "Z2 Axis, ")}" +
                    $"{((SyncAxesAlarms.Z3_Errors != AxisErrorCodes.NO_ERROR) ? "" : "Z3 Axis")}";
                sbMessage.AppendLine(SyncAxesAlarms.ReportVendorError());
            }

            if (!SyncAxesAlarms.IsSynchronized.Value)
            {
                HseEvents |= HseEvents.SYNC_AXES_ERROR;
                Location = $"Synchronized Axes";
                sbMessage.AppendLine("Synchronization is Disabled");
            }

            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    HseEvents |= HseEvents.USER_PROGRAM_ERROR;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    HseEvents |= HseEvents.COMMUNICATION;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
            }

            if (VacuumBedStatus.Value && PressureSensorStatus.Value)
            {
                HseEvents |= HseEvents.VACUUM_BED_PRESSURE;
                Location = $"Vacuum Bed";
                sbMessage.AppendLine("Low Pressure detected on Vacuum Bed");
            }

            if (CheckEStop())
            {
                HseEvents |= HseEvents.E_STOP;
                Location = "E-Stop";
                sbMessage.AppendLine("E-stop has been pressed");
            }

            if (CheckChamberBoard())
            {
                HseEvents |= HseEvents.FUSE_ERROR;
                Location = "Chamber Board";
                sbMessage.AppendLine("Check High Voltage Fuse on Chamber board");
            }

            if (CheckSafetySystem())
            {
                HseEvents |= HseEvents.SAFETY_SYSTEM;
                Location = "Lid or Door";
                sbMessage.AppendLine("Lid or Door has been opened");
            }

            HighVoltageFuseError fuseError = CheckHighVoltageFuseError();
            if (fuseError != HighVoltageFuseError.NO_FUSE_ERROR)
            {
                HseEvents |= HseEvents.FUSE_ERROR;
                Location = $"High Voltage Fuse {fuseError}";
                sbMessage.AppendLine($"Check HV Fuse on {fuseError} ");
            }

            fuseError = CheckMidVoltageFuseError();
            if (fuseError != HighVoltageFuseError.NO_FUSE_ERROR)
            {
                HseEvents |= HseEvents.FUSE_ERROR;
                Location = $"Mid Voltage Fuse {fuseError}";
                sbMessage.AppendLine($"Check Mid Fuse on {fuseError} ");
            }

            EventMessage = sbMessage.ToString();
            // Filted DisabledEvents
            HseEvents &= ~DisableEvents;

            // Trigger Events
            if (HseEvents != HseEvents.NO_EVENT)
            {
                var args = new HseEventArgs(HseEvents, Location, EventMessage);
                if ((HseEvents & HseEvents.CRITICAL_EVENT) != HseEvents.NO_EVENT)
                {
                    RaiseHseCriticalEvent(args);
                }
                else if ((HseEvents & HseEvents.NON_CRICITAL_EVENT) != HseEvents.NO_EVENT)
                {
                    RaiseHseWarning(args);
                }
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
