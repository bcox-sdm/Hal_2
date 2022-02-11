using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using System.Threading;
using System.Text;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using MathNet.Numerics.LinearAlgebra;
using System.IO;
using MathNet.Numerics.LinearAlgebra.Double;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public abstract class HseBase : ProductExtended, IHseBase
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


        protected AgitoMonitor _statusMonitor;
        protected AgitoMonitor _alarmsMonitor;
        private bool _latchNonCritialError;
        private bool _latchCritialError;
        protected List<Messenger> _messengers;
        protected List<Controller> _controllers;
        protected BeastModeParametersType BeastModeParameters;
        protected double[] _jamTimerStart = new double[] { 0, 0 };
        public event EventHandler<HAL_EventArgs> NonCriticalEvent;
        public event EventHandler<HAL_EventArgs> CriticalEvent;
        protected ManualResetEvent _mre = new ManualResetEvent(true);
        protected GcodeSegmentStreamer _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;

        #endregion Members

        #region Properties
        public abstract string ConfigFilePath { get; }
        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; } = new List<IToolHeadAlarms>();
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public EventParametersType EventParameters { get; set; }
        public HSE_Events Events { get; set; }
        public HSE_Events DisableEvents { get; set; }
        public string Location { get; set; }
        public string EventMessage { get; set; }
        public Dictionary<string, ICode> Codes { get; set; }

        // TODO: Temporary location of property for peripheral registers
        public Dictionary<int, PeripheralRegister> PeripheralMcodeRegisters { get; set; }

        #endregion Properties

        #region Constructor



        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public

        public override void CreateGcodes()
        {
            Codes = new Dictionary<string, ICode>();
            PeripheralMcodeRegisters = new Dictionary<int, PeripheralRegister>();

            // ------- Create Gcodes --------------//
            // Create insances of base gcode classes
            Gcode1 G1 = new Gcode1();
            Gcode4 G4 = new Gcode4();
            Gcode28 G28 = new Gcode28();
            Gcode92 G92 = new Gcode92();
            // Add base gcodes to dictionary
            Codes.Add("G1", G1);
            Codes.Add("G4", G4);
            Codes.Add("G28", G28);
            Codes.Add("G92", G92);

            // ------- Create Mcodes --------------//
            // Create insances of base mcode classes
            Mcode104 M104 = new Mcode104();
            Mcode106 M106 = new Mcode106();
            Mcode107 M107 = new Mcode107();
            Mcode109 M109 = new Mcode109();
            Mcode400 M400 = new Mcode400();
            Mcode900 M900 = new Mcode900();
            // Add base mcodes to dictionary
            Codes.Add("M104", M104);
            Codes.Add("M106", M106);
            Codes.Add("M107", M107);
            Codes.Add("M109", M109);
            Codes.Add("M400", M400);
            Codes.Add("M900", M900);
        }

        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected virtual void CheckAlarms()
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

            EventMessage = sbMessage.ToString();
            // Filted DisabledEvents
            Events &= ~DisableEvents;

            // Trigger Events
            ClassifyEventAndExecute(Events,
                () => { OnCriticalErrorEvent(new HAL_EventArgs(Events, Location, EventMessage)); },
                () => { OnNonCriticalErrorEvent(new HAL_EventArgs(Events, Location, EventMessage)); });
        }

        //public void Template()
        //{
        //    // do stuff 

        //    derrivedImplementation();

        //    baseImplementation();
        //}

        //private virtual void derivedImplementation()
        //{

        //}

        public override void CreateStatus()
        {
            // Load Configuration 
            var statusParameters = ConfigurationFileManager.LoadConfigurationFile<StatusParametersType>(($"{ConfigFilePath}{HSEFileNames.STATUS_PARAMS}"));

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, statusParameters.StatusRefreshPeriod);

            // Instiate
            ToolHeadStatusList = new List<IToolHeadStatus>();
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            EventParametersType eventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{ConfigFilePath}{HSEFileNames.EVENT_PARAMS}"));

            _alarmsMonitor = new AgitoMonitor(_messengers, eventParameters.EventRefreshPeriod);

            _alarmsMonitor.OnCycleEnded = CheckAlarms;
            // ToolHead Alarms

            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
                AgitoToolHeadAlarms toolHeadAlarms = new AgitoToolHeadAlarms(toolHead, toolHead.ID == HSE_ToolHeadID.T0);
                ToolHeadAlarmsList.Add(toolHeadAlarms);
                _alarmsMonitor.agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());
            }

            // Controller Alarms
            foreach (Controller controller in Controllers)
            {
                AgitoControllerAlarms controllerAlarm = new AgitoControllerAlarms(controller);
                ControllerAlarmList.Add(controllerAlarm);
                _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }

        public override void Connect()
        {
            bool successful = true;
            foreach (Controller controller in Controllers)
            {
                successful = controller.Connect();
                if (!successful)
                {
                    OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.COMMUNICATION,
                        $"Controller {controller.Messenger.IpAddress}",
                        "Not possible to Connect, Check connection and configuration"));
                }
            }
            if (successful)
            {
                if (EventParameters.EnableVersionCheck)
                {
                    Logger.WriteLine("\n***** Checking Versions ****");
                    ValidateVersions();
                }
            }
            else
            {
                Disconnect();
            }
        }

        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public override void CheckSystem()
        {
            IsChecking = true;
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.IsCommutated)
                {
                    axis.StartCommutation();
                    Thread.Sleep(1000);
                }
                if (!axis.IsCommutated)
                    OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", "Missing Commutation"));
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                    OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", $"{AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt)}"));
            }
            IsChecking = false;
        }

        public abstract string ReportVendorSpecificError();

        public override void ResetLatchedErrors()
        {
            IsAborted = false;
            ClearLatchedErrors();
        }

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

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public override void Disconnect()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
            base.Disconnect();
        }

        public bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false)
        {
            // default to active toolhead
            toolhead = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;
            double standbyTemp = UserParameters.ToolheadStandbyTemps[toolhead];

            double temp = ToolHeads[toolhead].Heater.GetTemp();
            double setpoint = ToolHeads[toolhead].Heater.GetSetPoint();

            if (waitCheckCooldown)
            {
                // special case for setpoints that are below temperatures that can be cooled easily
                if (setpoint < 100)
                {
                    return temp < Math.Max(100, standbyTemp);
                }

                return Math.Abs((setpoint - temp)) <= (setpoint * (percentThreshold / 100.0));
            }
            else
            {
                return temp > (setpoint * (100 - percentThreshold) / 100);
            }
        }

        #endregion Public

        #region Protected

        protected void ClearLatchedErrors()
        {
            Events = HSE_Events.NO_EVENT;
            _latchNonCritialError = false;
            _latchCritialError = false;
            ToolHeadAlarmsList.ForEach(t => ((AgitoToolHeadAlarms)t)._jamCounterActivated = false);
        }

        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        protected void ValidateVersions()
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

        protected void ClassifyEventAndExecute(HSE_Events events, Action criticalErrorAction, Action nonCriticalErrorAction)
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

        protected double GetHeaterSetPoint(int toolHead)
        {
            if (_toolHeads.Count > toolHead)
            {
                return _toolHeads[toolHead].Heater.GetSetPoint();

            }

            return 0;
        }

        #endregion Protected

        #endregion Methods

        #region Nested

        public class PeripheralRegister
        {
            public int requestReg;
            public Dictionary<char, int> setPointReg;
        }

        #endregion Nested
    }
}
