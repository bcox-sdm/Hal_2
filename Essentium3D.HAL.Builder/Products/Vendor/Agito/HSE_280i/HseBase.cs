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
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Blocking.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Blocking.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Tcodes;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public abstract class HseBase : ProductExtended, IHseBase
    {
        public HseBase()
        {
        }
        protected AgitoMonitor _statusMonitor { get; set; }
        protected AgitoMonitor _alarmsMonitor { get; set; }
        private bool _latchNonCritialError;
        private bool _latchCritialError;
        protected List<Messenger> _messengers;
        protected List<Controller> _controllers;

        // TODO: JM: Find the best place for BeastMode
        protected BeastModeParametersType BeastModeParameters;
        protected double[] _jamTimerStart = new double[] { 0, 0 };


        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; } = new List<IToolHeadAlarms>();
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public EventParametersType EventParameters { get; set; }

        public HSE_Events Events { get; set; }
        public HSE_Events DisableEvents { get; set; }
        public string Location { get; set; }
        public string EventMessage { get; set; }

        public event EventHandler<HAL_EventArgs> NonCriticalEvent;
        public event EventHandler<HAL_EventArgs> CriticalEvent;

        public Dictionary<string, ICode> codes = new Dictionary<string, ICode>();

        // TODO: Temporary location of property for peripheral registers
        public Dictionary<int, int[]> PeripheralMcodeRegisters { get; set; }


        void CreateBaseGcodes()
        {
            // ------- Create Gcodes --------------//
            // Create insances of base gcode classes
            Gcode1 G1 = new Gcode1();
            Gcode4 G4 = new Gcode4();
            Gcode28 G28 = new Gcode28();
            Gcode92 G92 = new Gcode92();
            // Add base gcodes to dictionary
            codes.Add("G1", G1);
            codes.Add("G4", G4);
            codes.Add("G28", G28);
            codes.Add("G92", G92);
            // Create insances of machine specific gcode classes
            Gcode12 G12 = new Gcode12();
            Gcode27 G27 = new Gcode27();
            // Add machine specific gcodes to dictionary
            codes.Add("G12", G12);
            codes.Add("G27", G27);

            // ------- Create Mcodes --------------//
            // Create insances of base mcode classes
            Mcode104 M104 = new Mcode104();
            Mcode106 M106 = new Mcode106();
            Mcode107 M107 = new Mcode107();
            Mcode140 M140 = new Mcode140();
            Mcode141 M141 = new Mcode141();
            Mcode142 M142 = new Mcode142();
            Mcode190 M190 = new Mcode190();
            Mcode191 M191 = new Mcode191();
            Mcode192 M192 = new Mcode192();
            Mcode900 M900 = new Mcode900();
            // Add base mcodes to dictionary
            codes.Add("M104", M104);
            codes.Add("M106", M106);
            codes.Add("M107", M107);
            codes.Add("M140", M140);
            codes.Add("M141", M141);
            codes.Add("M142", M142);
            codes.Add("M190", M190);
            codes.Add("M191", M191);
            codes.Add("M192", M192);
            codes.Add("M900", M900);
            // Create instances of machine specific mcode classes  
            Mcode420 M420 = new Mcode420(); //move to machine specific?
            Mcode255 M255 = new Mcode255(); //move to machine specific?
            // Add machine specific mcodes to dictionary
            codes.Add("M420", M420);
            codes.Add("M255", M255);

            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            Tcode0 T0 = new Tcode0();
            Tcode1 T1 = new Tcode1();
            // Add machine specific mcodes to dictionary
            codes.Add("T0", T0);
            codes.Add("T1", T1);

            // ----------- Peripheral Mcode register dictionary -----------// 
            // Create and store registers
            int[] m140Registers = new int[] { M140.RequestReg, M140.SetReg };
            int[] m141Registers = new int[] { M141.RequestReg, M141.SetReg };
            int[] m142Registers = new int[] { M142.RequestReg, M142.SetReg };
            int[] m190Registers = new int[] { M190.RequestReg, M190.SetReg };
            int[] m191Registers = new int[] { M191.RequestReg, M191.SetReg };
            int[] m192Registers = new int[] { M192.RequestReg, M192.SetReg };

            // Add registers to dictionary
            PeripheralMcodeRegisters = new Dictionary<int, int[]>();  // Make sure Iproduct is linked to this some way. Alexi
            PeripheralMcodeRegisters.Add(140, m140Registers);
            PeripheralMcodeRegisters.Add(141, m141Registers);
            PeripheralMcodeRegisters.Add(142, m142Registers);
            PeripheralMcodeRegisters.Add(190, m190Registers);
            PeripheralMcodeRegisters.Add(191, m191Registers);
            PeripheralMcodeRegisters.Add(192, m192Registers);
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
            StatusParametersType statusParameters = ConfigurationFileManager.LoadConfigurationFile<StatusParametersType>(($"{configFilePath}{HSEFileNames.STATUS_PARAMS}"));

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, statusParameters.StatusRefreshPeriod);

            // Instiate
            ToolHeadStatusList =  new List<IToolHeadStatus>();
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            EventParametersType eventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{configFilePath}{HSEFileNames.EVENT_PARAMS}"));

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

        // Move to iHSEBase
        protected void ClearLatchedErrors()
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

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public override void Disconnect()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
            base.Disconnect();
        }
    }
}
