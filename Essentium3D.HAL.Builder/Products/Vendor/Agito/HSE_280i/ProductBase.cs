using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using Essentium3D.Agito.Domain.Extensions;
using System.IO;
using System.Threading;
using Newtonsoft.Json;
using System.Text;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{

    public abstract class HseBase : ProductExtended, IHseBase
    {

        protected AgitoMonitor _statusMonitor { get; set; }
        protected AgitoMonitor _alarmsMonitor { get; set; }
        private bool _latchNonCritialError;
        private bool _latchCritialError;

        // TODO: JM: Find the best place for BeastMode
        protected BeastModeParametersType BeastModeParameters;
        protected double[] _jamTimerStart = new double[] { 0, 0 };


        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; }
        public List<IControllerAlarm> ControllerAlarmList { get; }
        public EventParametersType EventConfiguration { get; set; }

        public HSE_Events Events { get; set; }
        public HSE_Events DisableEvents { get; set; }
        public string Location { get; set; }
        public string EventMessage { get; set; }

        public event EventHandler<HAL_EventArgs> NonCriticalEvent;
        public event EventHandler<HAL_EventArgs> CriticalEvent;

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

        public override void CreateStatus()
        {

            // Load Configuration 
            StatusParametersType statusParameters = ConfigurationFileManager.LoadConfigurationFile<StatusParametersType>(($"{configFilePath}{HSEFileNames.STATUS_PARAMS}"));

            // create a monitor
            _statusMonitor = new AgitoMonitor(new List<Messenger> { Messenger101 }, statusParameters.StatusRefreshPeriod);

            // Instiate
            ToolHeadStatusList =  new List<IToolHeadStatus>();
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            EventParametersType eventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{configFilePath}{HSEFileNames.EVENT_PARAMS}"));

            _alarmsMonitor = new AgitoMonitor(new List<Messenger> { Messenger101 }, eventParameters.EventRefreshPeriod);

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
                if (EventConfiguration.EnableVersionCheck)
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


    public abstract class ProductExtended : ProductExtendedBase, IProductExtended
    {
        public abstract double PrintProgress { get; }
        public abstract TopoState TopoEnable { get; set; }
        public abstract double DynamicZOffset { get; set; }
        public abstract double TopoDisipationDistance { get; set; }

        public abstract void AbortCalibrationRoutine();
        public abstract void BedHomeRoughTouch();
        public abstract void BedMapping(int toolHead = 0);
        public abstract void CloseSafetyRelay();
        public abstract void OpenLatestDataLog();
        public abstract void OpenSafetyRelay();
        public abstract void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);
        public abstract void StartDataLogging();
        public abstract void StopDataLogging();
    }

    public abstract class ProductExtendedBase : ProductBase
    {
        public string FileDirectory { get; set; }

        public string FileName { get; set; }

        protected BedMappingParametersType BedMappingParameters { get; set; }

        protected BedMapResultsType BedMapResults { get; set; }
    }


    /// <summary>
    /// Base implementation commont to both single and dual head hse products. i.e. dualHeadHse should also derive from hseBase
    /// </summary>
    public abstract class ProductBase : IBuilder, IProductBase, IMachineStatus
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

        protected string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";
        // private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        // private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        // private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        protected string LogDataFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.LOG_DATA_FOLDER}";
        protected string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        protected List<AgitoToolhead> _toolHeads = new List<AgitoToolhead>();
        protected Register _enableDynamicJogLimits;
        protected Register _safeToolHeadDistance;
        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected AgitoToolhead _currentToolhead => _toolHeads[ActiveToolHeadId];

        #endregion Members

        #region Properties

        public List<IToolHeadHSE> ToolHeads => _toolHeads.ToList<IToolHeadHSE>();
        public IToolHeadHSE CurrentToolHead => _currentToolhead;

        public double Feedrate => GetFeedRate();

        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        internal List<Controller> Controllers { get; set; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CNCParametersType CNCParameters { get; set; }

        /// <summary>
        /// AgitoParameters
        /// </summary>
        public AgitoParametersType AgitoParameters { get; internal set; }

        /// <summary>
        /// UserParameters
        /// </summary>
        public UserParametersType UserParameters { get; set; }

        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public BedParametersType BedParameters { get; set; }

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolHeadStatus> ToolHeadStatusList { get; protected set; } = new List<IToolHeadStatus>();

        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICNCStatus CNCStatus { get; protected set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis X0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Y0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Z1 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected AgitoExtruder E0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoHeater H0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoToolhead T0 { get; set; }

        /// <summary>
        /// Agito Controller #0
        /// </summary>

        internal Controller Controller101 { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        internal List<Axis> Controller101Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        internal Messenger Messenger101 { get; set; }

        /// <summary>
        /// Main Axes
        /// </summary>
        protected List<AgitoMainAxis> MainAxes { get; set; }

        /// <summary>
        /// Heaters
        /// </summary>
        protected List<AgitoHeater> Heaters { get; set; }

        /// <summary>
        /// Extruders
        /// </summary>
        protected List<AgitoExtruder> Extruders { get; set; }

        public double XYDistance { get => UserParameters.XYDistance; set => UserParameters.XYDistance = value; }

        public double ZDistance { get => UserParameters.ZDistance; set => UserParameters.ZDistance = value; }

        public double EDistance { get => UserParameters.EDistance; set => UserParameters.EDistance = value; }

        public double XYSpeed { get => UserParameters.XYSpeed; set => UserParameters.XYSpeed = value; }

        public double ZSpeed { get => UserParameters.ZSpeed; set => UserParameters.ZSpeed = value; }

        public double ESpeed { get => UserParameters.ESpeed; set => UserParameters.ESpeed = value; }

        public int ActiveToolHeadId { get; set; }

        public bool IsAborted { get; protected set; }

        public bool IsChecking { get; protected set; }
        public bool IsMoving
        {
            get
            {
                var flag = false;
                _toolHeads.ForEach(t => flag |= t.IsInMotion);
                return flag;
            }
        }

        public bool IsConnected
        {
            get
            {
                bool connected = true;
                Controllers.ForEach(c => connected &= c.IsConnected);
                return connected;
            }
        }

        public bool IsPrinting => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;

        public bool IsCNCPaused => Controller101.CNCA.IsPaused;

        public virtual bool IsHoming
        {
            get
            {
                bool isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);
                return isHoming;
            }
        }

        public virtual bool IsHomeSuccessful
        {
            get
            {
                bool isHomeSuccessful = true;
                _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);
                return isHomeSuccessful;
            }
        }

        #endregion Properties

        #region Constructor

        public ProductBase()
        {

        }

        #endregion Constructor

        #region Events

        public static void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_101: {error}");
            Logger.WriteLine("-----------------------------");

        }

        #endregion Events

        #region Methods

        #region Public

        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            CreateConfigurations();
            CreateCommunicationPorts();
            CreateAxes();
            CreateAxesList();
            CreateControllers();
            CreateCncAxes();
            CreatePeripherals();
            CreateToolHead();
            CreateStatus();
        }

        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public abstract void CreateCommunicationPorts();

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public abstract void CreateAxes();

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public abstract void CreateAxesList();

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public abstract void CreateControllers();

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public abstract void CreateCncAxes();

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public abstract void CreateToolHead();

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public abstract void CreatePeripherals();

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public abstract void CreateConfigurations();

        /// <summary>
        /// Create status
        /// </summary>
        public abstract void CreateStatus();

        public abstract void SetHomePositions();

        public abstract void PrepareMachine();

        public abstract void Recover();

        public abstract dynamic GetStatus();

        public abstract void ResetLatchedErrors();

        private double GetFeedRate()
        {
            if (IsPrinting)
            {
                return Controller101.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller101.CNCA.DPosRef);
            }

            return _currentToolhead.Speed;
        }

        public virtual void AbortAll()
        {
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
        }

        public void StopAll()
        {
            MainAxes.ForEach(a => a.Stop());
            Extruders.ForEach(e => e.Stop());
        }

        public virtual bool HomeAll()
        {
            Z1.Home();

            Thread.Sleep(BedParameters.HomeWait);

            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (axis == Z1)
                {
                    continue;
                }
                axis.Home();
            }

            int i = 0;
            while (ToolHeads.Any(t => t.IsInMotion))
            {
                i = (i + 1) % 20;
                if (i == 0)
                {
                    Logger.WriteLine("Waiting for axes to stop");
                }
            }


            // This sets the max limit to the home position + offset, no matter the max limit was before. 
            // - Protects against not being able to complete a home sequence if someone messed up the z max limit value. 
            BedParameters.MaxLimit = Math.Round(BedParameters.HomePosition + BedParameters.MaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.
                                                                                                             // serialize JSON directly to a file
            string bedParamsPath = $"{configFilePath}{HSEFileNames.BED_PARAMS}";
            File.WriteAllText(bedParamsPath, JsonConvert.SerializeObject(BedParameters, Formatting.Indented));

            SetDefaultLimits();

            // If home is successful and we get to the end of the routine, return true.
            return IsHomeSuccessful;
        }

        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        void SetDefaultLimits()
        {
            //Set Limits,
            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.Disable();
                th._y.Disable();
                th._x.SetPositionLimits(th.X.MinPositionLimit, th.X.MaxPositionLimit);
                th._y.SetPositionLimits(th.Y.MinPositionLimit, th.Y.MaxPositionLimit);
                th._x.Enable();
                th._y.Enable();
            }

            SetZLimits(false);

        }

        /// <summary>
        /// Set z limits to hozzle with max offset if in print, this way both heads print.
        /// Set z limits to hozzle with min offset otherwise, this way you can not jog into either hozzle.
        /// </summary>
        /// <param name="inPrint"></param>
        public virtual void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset;
            zLimitOffset = _toolHeads[0].Offsets[2];

            Z1.Disable();
            Z1.SetPositionLimits(BedParameters.MinLimit + zLimitOffset, BedParameters.MaxLimit);
            Z1.Enable();
        }

        public virtual void EnableAll()
        {
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
            Heaters.ForEach(h => h.Enable());
        }

        public void MoveToPoint(double x, double y, double z, bool safeZFirst = false)
        {
            _currentToolhead.Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & _currentToolhead.Z.IsInMotion)
            {
                Thread.Sleep(50);
                if (IsAborted)
                {
                    return;
                }
            }
            if (IsAborted)
            {
                return;
            }
            _currentToolhead.X.MoveAbsolute(x, XYSpeed);
            _currentToolhead.Y.MoveAbsolute(y, XYSpeed);
        }

        public void GroupMoveRelative(MoveRelativeCommand distances)
        {
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? this.ZSpeed : distances.ZSpeed);
        }

        public virtual void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
        }

        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controllers.Any(c => c.AxesError);

        /// <summary>
        /// Connect to control system
        /// </summary>
        public abstract void Connect();

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public virtual void Disconnect()
        {
            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.Disconnect();
            }
        }

        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public abstract void CheckSystem();

        /// <summary>
        /// Reset all axes
        /// </summary>
        public virtual void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = ToolHeadStatusList.Select(th => th.HEnable.Value == ON_OFF.ON).ToList();
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                agitoHeater.Reset();
                if (!b)
                {
                    agitoHeater.Disable();
                }
            }
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #endregion Methods

        #region Nested


        #endregion Nested
    }
}
