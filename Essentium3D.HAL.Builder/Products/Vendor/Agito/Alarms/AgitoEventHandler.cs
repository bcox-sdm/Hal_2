using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoEventHandler : AgitoMonitor, IHAL_EventHandler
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
         *      
         *      Undervoltage Errors:
         *      
         *      NOT RELEVANT    X
         *      UnderVoltage	1
         *      Normal	        0
         *      
         *      Errors                 X0  Y0  E0  H0  X1  Y1  E1  H1  Z1  Z2  Z3
         *      HIGH V T0 Fuse	        1	1	X   X   X   X   X   X	0	0	0
         *      HIGH V T1 Fuse          X   X   X   X	1	1	X   X	0	0	0
         *      HIGH V General Fuse	1	1	0	0	1	1	0	0	0	0	0   0
         *      
         *		
         */
        #endregion Description

        #region Members

        private readonly List<AgitoToolhead> _toolHeads;
        private readonly List<Axis> _syncAxes;
        private readonly List<Controller> _controllers;
        private readonly IProduct _product;
        private double[] _jamTimerStart = new double[] { 0, 0 };
        private bool _latchNonCritialError;
        private bool _latchCritialError;
        private CNC _cnc;
        private BeastModeParametersType _beastModeParameters;

        #endregion Members

        #region Properties

        // Moved to IHSEBAse
        public event EventHandler<HAL_EventArgs> NonCriticalEvent;

        public event EventHandler<HAL_EventArgs> CriticalEvent;

        // Moved to IHSEBAse
        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; private set; } = new List<IToolHeadAlarms>();

        // Moved to IHSEBAse
        public List<IControllerAlarm> ControllerAlarmList { get; private set; } = new List<IControllerAlarm>();

        // Moved to ISyncBed
        public ISyncAxesAlarms SyncAxesAlarms { get; private set; }

        // Moved to IHSE280_iPeripherals
        public IPeripheralsAlarms PeripheralsAlarms { get; private set; }

        // Moved to HSE_Base
        public EventParametersType Configuration { get; set; }

        public HSE_Events Events { get; private set; }
      
        public HSE_Events DisableEvents { get; set; }
        
        public string Location { get; private set; }
        
        public string EventMessage { get; private set; }

        #endregion Properties

        #region Constructor

        public AgitoEventHandler(List<Controller> controllers, List<AgitoToolhead> toolheads, List<Messenger> messengers, List<Axis> syncAxes, IProduct product, EventParametersType configuration, BeastModeParametersType beastModeParameters) : base(messengers, configuration.EventRefreshPeriod)
        {
            Configuration = configuration;
            _toolHeads = toolheads;
            _controllers = controllers;
            _product = product;
            _syncAxes = syncAxes;
            _cnc = controllers[0].CNCA;
            OnCycleEnded = CheckSystem;  //TODO: JM: Move to HSE280iBAse.Builder.CreateStatus()
            _beastModeParameters = beastModeParameters;
            Build();
            CreateAgitoStatusItems();
        }

        #endregion Constructor

        #region Methods

        #region Public

        // Move to HSEBase abstract and explicit to HSE280iBAse
        public string ReportVendorSpecificError()
        {
            var sb = new StringBuilder();

            ToolHeadAlarmsList.ForEach(t => sb.Append(t.ReportVendorError()));
            ControllerAlarmList.ForEach(c => sb.Append(c.ReportVendorError()));

            sb.Append(SyncAxesAlarms.ReportVendorError());
            sb.Append(PeripheralsAlarms.ReportVendorError());

            return sb.ToString();
        }

        // Move to iHSEBase
        public void ClearLatchedErrors()
        {
            Events = HSE_Events.NO_EVENT;
            _latchNonCritialError = false;
            _latchCritialError = false;
            ToolHeadAlarmsList.ForEach(t => ((AgitoToolHeadAlarms)t)._jamCounterActivated = false);
        }

        // Move to iHSEBase
        /// <summary>
        /// Trigger Non Critical Event
        /// </summary>
        /// <param name="error"></param>
        public virtual void OnNonCriticalErrorEvent(HAL_EventArgs args)
        {
            if ((args.Event & ~DisableEvents) != HSE_Events.NO_EVENT)
            {
                if (!_latchNonCritialError)
                {
                    _latchNonCritialError = true;
                    NonCriticalEvent?.Invoke(this, args);
                }
            }
        }

        // Move to iHSEBase
        /// <summary>
        /// Trigger Critical Event
        /// </summary>
        /// <param name="error"></param>
        public virtual void OnCriticalErrorEvent(HAL_EventArgs args)
        {
            // JJF -- Can we do something like this later? 
            // JJF -- if (args.HasEvent(EventCode) && !DisableEvents) 

            if ((args.Event & ~DisableEvents) != HSE_Events.NO_EVENT)
            {
                if (!_latchCritialError)
                {
                    _latchCritialError = true;
                    CriticalEvent?.Invoke(this, args);
                }
            }
        }

        // Move to HSEBAse
        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        public void ValidateVersions()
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

        //Move to HSEBAse
        internal void ClassifyEventAndExecute(HSE_Events events, Action criticalErrorAction, Action nonCriticalErrorAction)
        {
            bool isCriticalEvent = (events & HSE_Events.CRITICAL_EVENT) != HSE_Events.NO_EVENT;
            bool isNonCriticalEvent = (events & HSE_Events.NON_CRICITAL_EVENT) != HSE_Events.NO_EVENT;
            if (isCriticalEvent)
            {
                criticalErrorAction();
                return;
            }
            if (isNonCriticalEvent)
            {
                nonCriticalErrorAction();
                return;
            }
        }

        // Remove method and move contect to HSE280iBAse.Build.CreateStatus()
        internal void CreateAgitoStatusItems()
        {
            // ToolHead Alarms
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
                AgitoToolHeadAlarms toolHeadAlarms = new AgitoToolHeadAlarms(toolHead, toolHead.ID == HSE_ToolHeadID.T0);
                ToolHeadAlarmsList.Add(toolHeadAlarms);
                agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());
            }

            // Controller Alarms
            foreach (Controller controller in _controllers)
            {
                AgitoControllerAlarms controllerAlarm = new AgitoControllerAlarms(controller);
                ControllerAlarmList.Add(controllerAlarm);
                agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            // Sync Axes Alarms
            SyncAxesAlarms = new AgitoSyncAxesAlarms(_syncAxes);
            agitoStatusItems.AddRange((SyncAxesAlarms as AgitoSyncAxesAlarms).CreateStatusList());

            PeripheralsAlarms = new AgitoPeripheralsAlarms(_product);
            agitoStatusItems.AddRange((PeripheralsAlarms as AgitoPeripheralsAlarms).CreateStatusList());
        }

        #endregion Public

        #region Private


        // Move to HSEBase as abstract and HSE280iBAse as explicit ALL BELOW this line
        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        private void CheckSystem()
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
                    if ((currentTime - _jamTimerStart[(int)thAlarm.ID]) >= _beastModeParameters.JamTimePeriod)
                    {
                        if (thAlarm.JammingCounter.Value >= _beastModeParameters.JamCounterThreshold)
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

        #endregion Private

        #endregion Methods
    }
}
