using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Essentium3D.Hse.Models
{
    public abstract class HseBase : HseProductBase, IHse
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

        public event EventHandler<HseEventArgs> NonCriticalEvent;
        public event EventHandler<HseEventArgs> CriticalEvent;
        protected AgitoMonitor _statusMonitor;
        protected AgitoMonitor _alarmsMonitor;
        private bool _latchNonCritialError;
        private bool _latchCritialError;
        protected List<Messenger> _messengers;
        protected List<Controller> _controllers;
        protected double[] _jamTimerStart = new double[] { 0, 0 };
        protected ManualResetEvent _mre = new ManualResetEvent(true);
        protected GcodeSegmentStreamerBase _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;
        protected StatusSettings _statusSettings;
        protected EventSettingsCommon _eventSettingsCommon;


        #endregion Members

        #region Properties

        public abstract string ConfigFilePath { get; }
        public List<ITooleadAlarms> ToolHeadAlarmsList { get; } = new List<ITooleadAlarms>();
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public EventSettingsCommon EventSettings { get; set; }
        public Events Events { get; set; }
        public Events DisableEvents { get; set; }
        public string Location { get; set; }
        public string EventMessage { get; set; }
        public Dictionary<string, ICode> Codes { get; set; }
        public Dictionary<int, Mcode> PeripheralMCode { get; set; }  = new Dictionary<int, Mcode>();
        public Dictionary<int, PeripheralRegister> PeripheralMcodeRegisters { get; set; } // DEPRICATED, replaced by PeripheralMCode used in the HAL. TODO: delete references.
        public Version MinFirmwareVersion { get; set; }
        public Version MinUserProgramVersion { get; set; }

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
            var G4 = new Gcode4();
            var G28 = new Gcode28();
            var G92 = new Gcode92();
            // Add base gcodes to dictionary
            Codes.Add("G4", G4);
            Codes.Add("G28", G28);
            Codes.Add("G92", G92);

            // ------- Create Mcodes --------------//
            // Create insances of base mcode classes
            var M104 = new Mcode104(_toolHeads);
            var M106 = new Mcode106(_toolHeads);
            var M107 = new Mcode107(_toolHeads);
            var M109 = new Mcode109(_toolHeads);
            var M140 = new Mcode140();
            var M141 = new Mcode141();
            var M142 = new Mcode142();
            var M190 = new Mcode190();
            var M191 = new Mcode191();
            var M192 = new Mcode192();
            var M205 = new Mcode205();
            var M400 = new Mcode400(_toolHeads);
            var M420 = new Mcode420();
            var M900 = new Mcode900();
            // Add base mcodes to dictionary
            Codes.Add("M104", M104);
            Codes.Add("M106", M106);
            Codes.Add("M107", M107);
            Codes.Add("M109", M109);
            Codes.Add("M140", M140);
            Codes.Add("M141", M141);
            Codes.Add("M142", M142);
            Codes.Add("M190", M190);
            Codes.Add("M191", M191);
            Codes.Add("M192", M192);
            Codes.Add("M205", M205);
            Codes.Add("M400", M400);
            Codes.Add("M420", M420);
            Codes.Add("M900", M900);

            // Add common peripheral codes here. 
            PeripheralMCode.Add(106, M106);
            PeripheralMCode.Add(107, M107);
            PeripheralMCode.Add(140, M140);
            PeripheralMCode.Add(141, M141);
            PeripheralMCode.Add(142, M142);
            PeripheralMCode.Add(190, M190);
            PeripheralMCode.Add(191, M191);
            PeripheralMCode.Add(192, M192);
        }

        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected virtual void CheckAlarms()
        {
            var sbMessage = new StringBuilder();

            // General Axes Errors
            foreach (ITooleadAlarms thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisError)
                {
                    if (thAlarm.isAxisCriticalError)
                    {

                        Events |= Events.AXES_CRITICAL_ERRORS;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                        continue;
                    }
                    if (thAlarm.isAxisNonCriticalError)
                    {

                        Events |= Events.AXES_NON_CRITICAL_ERROR;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                    }
                }

                if (((thAlarm as AgitoToolheadAlarms).StatRegE.Value & StatReg.SATURATION_HI_WARNING) == StatReg.SATURATION_HI_WARNING)
                {
                    Events |= Events.EXTRUDER_CURRENT_SATURATION;
                    Location = $"ToolHead {thAlarm.ID}.Extruder ";
                    sbMessage.AppendLine($"Current is limited due saturation");
                }

                if (thAlarm.HozzleSafety.Value)
                {
                    Events |= Events.HOZZLE_SAFETY_BOARD;
                    var sb = new StringBuilder();
                    sb.Append($"Hozzle {thAlarm.ID}");
                    Location = sb.ToString();
                    sbMessage.AppendLine("Hozzle Temperature read is out of limits or disconnected");
                }
            }


            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    Events |= Events.USER_PROGRAM_ERROR;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    Events |= Events.COMMUNICATION;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
            }

            EventMessage = sbMessage.ToString();
            Events &= ~DisableEvents;

            // Trigger Events
            ClassifyEventAndExecute(Events,
                () => { OnCriticalErrorEvent(new HseEventArgs(Events, Location, EventMessage)); },
                () => { OnNonCriticalErrorEvent(new HseEventArgs(Events, Location, EventMessage)); });
        }

        protected virtual void CheckPeripheralMcodeStatus()
        {

        }
        protected abstract void CreatePeripheralStatus();
        public override void CreateStatus()
        {
            // Load Configuration 

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, _statusSettings.StatusRefreshPeriod);
            _statusMonitor.OnCycleEnded = CheckPeripheralMcodeStatus;

            // Instiate
            ToolHeadStatusList = new List<IToolheadStatus>();

            foreach (var toolHead in _toolHeads)
            {
                var toolHeadStatus = new AgitoToolheadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }


            _alarmsMonitor = new AgitoMonitor(_messengers, _eventSettingsCommon.EventRefreshPeriod);

            _alarmsMonitor.OnCycleEnded = CheckAlarms;

            foreach (var toolHead in _toolHeads)
            {
                //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
                var toolHeadAlarms = new AgitoToolheadAlarms(toolHead, toolHead.ID == ToolHeadId.T0);

                ToolHeadAlarmsList.Add(toolHeadAlarms);

                _alarmsMonitor.agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());
            }

            Dictionary<ControllerWareVersions, Version> controllerWareVersions = new Dictionary<ControllerWareVersions, Version>
            {
                {ControllerWareVersions.Firmware, MinFirmwareVersion },
                {ControllerWareVersions.UserProgram, MinUserProgramVersion }
            };

            // Controller Alarms
            foreach (Controller controller in Controllers)
            {
                var controllerAlarm = new AgitoControllerAlarms(controller, controllerWareVersions);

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
                    OnCriticalErrorEvent(new HseEventArgs(Events.COMMUNICATION,
                        $"Controller {controller.Messenger.IpAddress}",
                        "Not possible to Connect, Check connection and configuration"));
                }
            }
            if (successful)
            {
                if (EventSettings.EnableVersionCheck)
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
                    OnCriticalErrorEvent(new HseEventArgs(Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", "Missing Commutation"));
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                    OnCriticalErrorEvent(new HseEventArgs(Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", $"{AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt)}"));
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
        public virtual void OnNonCriticalErrorEvent(HseEventArgs args)
        {
            if ((args.Event & ~DisableEvents) != Events.NO_EVENT)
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
        public virtual void OnCriticalErrorEvent(HseEventArgs args)
        {
            // JJF -- Can we do something like this later? 
            // JJF -- if (args.HasEvent(EventCode) && !DisableEvents) 

            if ((args.Event & ~DisableEvents) != Events.NO_EVENT)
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
            double standbyTemp = UserSettings.ToolheadStandbyTemps[toolhead];

            double temp = ToolHeads[toolhead].Heater.GetTemp();
            double setpoint = ToolHeads[toolhead].Heater.GetSetPoint();

            if (waitCheckCooldown)
            {
                // special case for setpoints that are below temperatures that can be cooled easily
                if (setpoint < 100)
                {
                    return temp < Math.Max(100, standbyTemp);
                }

                return Math.Abs(setpoint - temp) <= setpoint * (percentThreshold / 100.0);
            }
            else
            {
                return temp > setpoint * (100 - percentThreshold) / 100;
            }
        }

        #endregion Public

        #region Protected

        protected void ClearLatchedErrors()
        {
            Events = Events.NO_EVENT;
            _latchNonCritialError = false;
            _latchCritialError = false;
            ToolHeadAlarmsList.ForEach(t => ((AgitoToolheadAlarms)t)._jamCounterActivated = false);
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
                    OnNonCriticalErrorEvent(new HseEventArgs(Events.SOFTWARE_ERROR,
                        $"Controller {ControllerAlarmList[i].ID}",
                        $"Firmware needs to be upgraded to {MinFirmwareVersion}"));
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
                    OnNonCriticalErrorEvent(new HseEventArgs(Events.SOFTWARE_ERROR,
                        $"Controller {ControllerAlarmList[i].ID}",
                        $"UP version needs to be upgraded to {MinUserProgramVersion}"));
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

        protected void ClassifyEventAndExecute(Events events, Action criticalErrorAction, Action nonCriticalErrorAction)
        {
            bool isCriticalEvent = (events & Events.CRITICAL_EVENT) != Events.NO_EVENT;
            bool isNonCriticalEvent = (events & Events.NON_CRICITAL_EVENT) != Events.NO_EVENT;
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
