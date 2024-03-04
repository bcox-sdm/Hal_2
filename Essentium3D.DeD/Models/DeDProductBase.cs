using CommonApp;
using CommonApp.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.DeD.Settings;
using System.Threading;
using Essentium3D.Support.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.ModelLibrary;
using Essentium3D.DeD.Interfaces;
using Common.Events;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using System.IO;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Internal.Domain.Enums;
using CommonNet6.Interfaces;

namespace Essentium3D.DeD.Models
{
    public abstract class DeDProductBase : AgitoCncMachineBase, IBuilder
    {
        #region Members
        protected double _totalProbeSamples = 1;
        protected double _currentProbeSample = 0;
        protected double _totalCalibrationStages = 1;
        protected double _currentCalibrationStage = 0;
        protected double _totalHeadsCalibrating = 1;
        protected double _currentHeadCalibrating = 0;
        protected string _resultsDir = "";


        protected ManualResetEvent _mre = new ManualResetEvent(true);
        #endregion

        #region EventsCommunication

        protected MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }
        protected void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents = HseEvents.NO_EVENT;
        }
        protected void TerminateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler, Sender: {Sender.Describe()}");
            Disconnect();
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler Finished Disconnect");
        }
        protected void TerminateMachineHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler, Sender: {Sender.Describe()}");
            MachineMaker.Shutdown(false);
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler Finished");
        }


        #endregion EventsCommunication

        #region Protected

        protected virtual void StatusMonitor_OnCycleEnded()
        {

        }

        

        protected virtual void CheckAlarms()
        {
            TaskEventBase Task = null;

            // General Axes Errors

            foreach (IControllerAlarm controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    DoOneEvent(HseEvents.USER_PROGRAM_ERROR, controller.ModelName, $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.USER_PROGRAM_ERROR) != 0)
                {
                    ReportedEvents &= ~HseEvents.USER_PROGRAM_ERROR;
                    Task = HseEventArgs.Task(this, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.USER_PROGRAM_ERROR,
                                                                                    controller.ModelName, ""), Task);
                }

                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    DoOneEvent(HseEvents.COMMUNICATION, controller.ModelName, $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.COMMUNICATION) != 0)
                {
                    ReportedEvents &= ~HseEvents.COMMUNICATION;
                    Task = HseEventArgs.Task(this, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.COMMUNICATION,
                                                                                    controller.ModelName, ""), Task);
                }

            }

            if (Task != null)
            {
                CommonEvents.Processor.AddTask(Task);
            }
        } //TODO: could be refactor to remove HSE dependancies
        protected HseEvents ReportedEvents = HseEvents.NO_EVENT; //TODO: could be refactor to remove HSE dependancies
        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEventBase Task)
        {
            if (!DisableEvents.HasFlag(EventToDo))               // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    MainState ApplicableCriticalStates = PrinterStates.AllStates;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableCriticalStates);

                    ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;

                    Task = HseEventArgs.Task(this, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
                }
            }
        } //TODO: could be refactor to remove HSE dependancies


        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
        {
            // Alexie - Need to make a change to .MinPositionLimit (and max) those properties read/write from the controller
            //          They do not actually return the config values. 

            foreach (var th in ToolHeads)
            {
                if (th.ID == 0)
                {
                    th.X.SetPositionLimits((th.X as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.X as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                    th.Y.SetPositionLimits((th.Y as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.Y as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                }
            }
            SetZLimits(false);
        }

        #endregion

        #region IBuilder
        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            try
            {
                // JJF -- wrap in try/catch just for debugging 
                CreateParameters();
                CreateCommunicationPorts();
                CreateAxes();
                CreateAxesList();
                CreateControllers();
                CreateCncAxes();
                CreatePeripherals();
                CreateToolHead();
                CreateGcodes();
                CreateStatus();
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
        public abstract void CreateParameters();
        public virtual void CreateGcodes()
        {
            Codes = new Dictionary<string, ICode>();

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
            var M205 = new Mcode205();
            var M400 = new Mcode400(ToolHeads.ToList<IToolhead>());
            var M420 = new Mcode420();
            var M900 = new Mcode900();
            // Add base mcodes to dictionary
            Codes.Add("M205", M205);
            Codes.Add("M400", M400);
            Codes.Add("M420", M420);
            Codes.Add("M900", M900);
        }
        public virtual void CreateStatus()
        {
            // Load Configuration 
            // Instiate
            ToolHeadStatusList = new List<IToolStatus>();

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, _statusSettings.StatusRefreshPeriod);
            _statusMonitor.OnCycleEnded -= StatusMonitor_OnCycleEnded;
            _statusMonitor.OnCycleEnded += StatusMonitor_OnCycleEnded;

            _alarmsMonitor = new AgitoMonitor(_messengers, _eventSettingsCommon.EventRefreshPeriod);
            _alarmsMonitor.OnCycleEnded -= CheckAlarms;
            _alarmsMonitor.OnCycleEnded += CheckAlarms;

            var controllerWareVersions = new Dictionary<ControllerWareVersions, Version>
            {
                {ControllerWareVersions.Firmware, MinFirmwareVersion },
                {ControllerWareVersions.UserProgram, MinUserProgramVersion }
            };

            // Controller Alarms
            for (int i = 0; i < Controllers.Count; i++)
            {
                var controllerAlarm = new AgitoControllerAlarms(Common.Events.ModelNameConversions.Controller(i), Controllers[i], controllerWareVersions);

                ControllerAlarmList.Add(controllerAlarm);

                _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }
        /// <summary>
        /// Create the peripheral status, intended to be called inside CreateStatus before updating the monitors
        /// </summary>
        protected abstract void CreatePeripheralStatus();
        #endregion

        #region DED.Toolhead
        protected sealed override List<IToolhead> BasicToolHeads => ToolHeads.ToList<IToolhead>();  // Used on base clases
        public List<AgitoDedToolhead> ToolHeads { get; private set; } =  new List<AgitoDedToolhead>();
        public AgitoDedToolhead CurrentToolHead => ToolHeads[ActiveToolHeadId];
        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public IBedSettings BedSettings { get; set; }
        public List<IToolAlarm> ToolHeadAlarmsList { get; } = new List<IToolAlarm>();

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
        protected AgitoMainAxis Z0 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected AgitoExtruder E0 { get; set; }

        /// <summary>
        /// Extruders
        /// </summary>
        protected List<AgitoExtruder> Extruders { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoDedToolhead T0 { get; set; }

        /// <summary>
        /// Returns involved toolheads on a gcode file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolheadsOnGcode(string gcode)
        {
            var involvedToolheads = new List<int>();

            int currentToolhead = 0;

            if (!File.Exists(gcode))
                return involvedToolheads;

            using (FileStream fs = File.Open(gcode, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string s;
                while ((s = sr.ReadLine()) != null)
                {
                    s = s.Trim();
                    if (s.StartsWith(";"))
                        continue;

                    //TODO: Parse to support N number of toolheads

                    if (s.Contains(';'))
                    {
                        s = s.Split(";")[0];
                    }

                    if (s.StartsWith("T0"))
                    {
                        currentToolhead = 0;
                    }

                    if (s.StartsWith("T1"))
                    {
                        currentToolhead = 1;
                    }

                    if (s.StartsWith("G") && s.Contains('E') && !involvedToolheads.Contains(currentToolhead))
                    {
                        if (!involvedToolheads.Contains(currentToolhead))
                        {
                            involvedToolheads.Add(currentToolhead);
                        }
                    }


                }
            }
            return involvedToolheads;

        }
        public abstract bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public abstract bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);

        /// <summary>
        /// UserParameters
        /// </summary>
        public void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            var X = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.X];
            var Y = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            var Z = CurrentToolHead.Z.Position + CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.Z];

            if (retractExtruder)
            {
                var eSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];

                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            var prevXYSpeed = XYSpeed;
            var prevZSpeed = ZSpeed;

            XYSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];

            MoveToPoint(X, Y, Z, true);

            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;
        }

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolStatus> ToolHeadStatusList { get; protected set; } = new List<IToolStatus>();

        public override void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (var t in ToolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{t.Z.Position}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }

        public override void MoveToPoint(double x, double y, double z, bool safeZFirst = false) //TODO: 
        {
            CurrentToolHead.Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & CurrentToolHead.Z.IsInMotion)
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
            CurrentToolHead.X.MoveAbsolute(x, XYSpeed);
            CurrentToolHead.Y.MoveAbsolute(y, XYSpeed);
        }
        #endregion

        #region Properties
        public override bool IsHoming
        {
            get
            {
                var isHoming = false;
                ToolHeads.ForEach(t => isHoming |= t.IsHoming);

                return isHoming;
            }
        }
        public override bool IsPaused { get => Messenger101.GetRegister<bool>(Registers.Controller101.PRINT_PAUSED); set => Messenger101.SetRegister(Registers.Controller101.PRINT_PAUSED, value); }
        public override string ConfigFilePath => $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        public bool IsSynchronized => Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z);
        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;
        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(Registers.Controller101.TOUCH_DONE_CAL);
        public override bool StepMode { get { return Controller101.CNCA.StepMode == ON_OFF.ON; } set { Controller101.CNCA.StepMode = value? ON_OFF.ON: ON_OFF.OFF; } }
        public override int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }
        public CalibrationSettings CalibrationSettings { get; set; }
        public double CalibrationMinZ { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.MIN_Z_CAL)); set => Controller101.SetRegister(Registers.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value)); }
        public double CalibrationProgress => GetCalibrationStatus();
        public FileWatcherList<Point3D> BedMappingResults { get; set; } = new FileWatcherList<Point3D>();
        public FileWatcherList<GoToPoint> BedMappingPoints { get; set; } = new FileWatcherList<GoToPoint>();
        public bool zWasManuallyZeroed { get; set; }
        public IStatusItem<bool> CalibrationSensorStatus { get; protected set; }
        public IDigitalInput CalibrationSensor { get; protected set; }

        public IDedLaser Laser { get; protected set; }
        public IStatusItem<bool> LaserStatus { get; protected set; }
        public IStatusItem<bool> LaserWarningSignal { get; protected set; }
        public IStatusItem<bool> LaserErrorSignal { get; protected set; }

        #endregion

        #region Constructor

        public DeDProductBase()
        {
            CommonEvents.InitializeEvents(typeof(AppEvents));

            var EventContainers = new List<Type>() { typeof(CommonEvents) };
            MachineMaker = new InitEventProcessor("HseBase", EventContainers);

            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ResetEventLatchHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
            GatedEventBase.Subscribe(CommonEvents.TerminateMachine, TerminateMachineHandler);
        }

        #endregion Constructor

        #region Public Methods
        public override void AbortAll()
        {
            IsAborted = true;
            IsPaused = false;
            Laser.Abort();
            AbortCalibrationRoutine();
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
        }

        public void AbortCalibrationRoutine()
        {
            _mre.Reset();

            if (IsCalibrationTouchActive)
            {

                // Reset position limits if aborted.
                SetDefaultLimits();

                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
            }
            Controller101.SetRegister(Registers.Controller101.START_TOUCH_ROUTINE_T0, false);
            Controller101.SetRegister(Registers.Controller101.START_TOUCH_ROUTINE_CAL, false);
        }

        public override void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset = 0;
            double zBedMinPosition = 0;
            List<double> thZOffsets = new List<double>();

            // Get list of toolhead Z offsets. 
            ToolHeads.ForEach(th => thZOffsets.Add(th.Offsets[2]));

            if (inPrint)
            {

                zLimitOffset = thZOffsets.Min();
                zBedMinPosition = BedSettings.MinPositionOnPrint;
            }
            else
            {

                zLimitOffset = thZOffsets.Max();
                zBedMinPosition = BedSettings.MinPositionOnNonPrint;
            }

            //Z0.Disable();
            Z0.SetPositionLimits(zBedMinPosition, ToolHeads[0].Z.HomePosition);
            //Z0.Enable();
        }

        public double GetCalibrationTouchSample()
        {
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.SAMPLE_CAL));
        }
        public TriggerSourceType GetCalibrationTouchSource()
        {
            return (TriggerSourceType)(object)Controller101.GetRegister<int>(Registers.Controller101.PROBE_SOURCE_CAL);
        }

        public void StartCalibrationTouchRoutine()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch,
                                               "Start Cal Touch Routine: Z axis not syncronized."));
                return;
            }

            Logger.WriteDebug($"Starting Touch Routine");
            Z0.Enable();
            Controller101.SetRegister<int>(Registers.Controller101.Z_SEARCH_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister<int>(Registers.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
        }
        public void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            throw new NotImplementedException();
        }
        public void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            throw new NotImplementedException();
        }

        public override void Connect()
        {
            if (!IsConnected)
                base.Connect();
            if (IsConnected)
            {
                Controller101.Messenger.SetParameter<int>("InTargetTol", X0.InitialConfiguration.InTargetTol, X0.PortIdChar);
                Controller101.Messenger.SetParameter<int>("InTargetTime", X0.InitialConfiguration.InTargetTime, X0.PortIdChar);
                Controller101.Messenger.SetParameter<int>("InTargetTol", Y0.InitialConfiguration.InTargetTol, Y0.PortIdChar);
                Controller101.Messenger.SetParameter<int>("InTargetTime", Y0.InitialConfiguration.InTargetTime, Y0.PortIdChar);
            }
        }



        public override void DisableAll()
        {
            //base.DisableAll(); Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
        }

        public override void Disconnect()
        {
            base.Disconnect();
        }

        public override void EnableAll()
        {
            //base.EnableAll(); Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override void OpenLatestDataLog()
        {
            throw new NotImplementedException();
        }

        public override string ReportVendorSpecificError()
        {
            throw new NotImplementedException();
        }

        public override void ResetAxes()
        {
            // base.ResetAxes(); Calls to the heater are not compatable because its not a motor drive, its an io module.
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
        }



        /// <summary>
        /// True means the X and Y drives are enabled. False means disabled. 
        /// </summary>
        /// <returns></returns>
        public bool AreHWProtectBitsHigh()
        {
            var noErrorX = ((ToolHeads[0].X as Axis).HWProtectBits & HWProtectBits.STO_2) == HWProtectBits.NO_ERROR;
            var noErrorY = ((ToolHeads[0].Y as Axis).HWProtectBits & HWProtectBits.STO_2) == HWProtectBits.NO_ERROR;
            var noError = noErrorX && noErrorY;

            return !noError;
        }
        public override bool CommutateMainAxes(ComtMode comtMode)
        {
            if (AreHWProtectBitsHigh())
            {
                Logger.WriteError("Commutation can not run while power to motor drives is disabled.");

                return false;
            }
            else
            {
                // Give time for power to settle before commutating
                Thread.Sleep(1000);

                DisableEvents |= HseEvents.AXES_NON_CRITICAL_ERROR;

                AgitoDEDToolAlarms thAlarm0 = (AgitoDEDToolAlarms)ToolHeadAlarmsList[0];

                if (thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) && thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                    return true; // Do not commutate if not needed.

                // Only need to do for T0 because T1 shares the same xy axes. 
                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    (T0.X as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.X as AgitoMainAxis).StartCommutation();
                }
                if (!thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    (T0.Y as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.Y as AgitoMainAxis).StartCommutation();
                }


                Logger.WriteDebug("Commutating XY Axes.");

                while (T0.IsCommutating)
                {
                    Thread.Sleep(500);
                    Logger.WriteDebug("Waiting for Commutation.");
                }

                bool comtSuccessful = true;

                if (ToolHeads[0].X.IsCommutated)
                {
                    Logger.WriteDebug($" X0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" X0 Commutation Failed");
                    comtSuccessful &= false;
                }
                if (ToolHeads[0].Y.IsCommutated)
                {
                    Logger.WriteDebug($" Y0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" Y0 Commutation Failed");
                    comtSuccessful &= false;
                }

                DisableEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;

                // Return true if succesfully commutated or false if not. 
                if (comtSuccessful)
                    return true;
                else
                    return false;
            }
        }

        #endregion

        #region Private Methods
        private double GetCalibrationStatus()
        {
            return ((_currentCalibrationStage + _currentProbeSample / _totalProbeSamples) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;
        }
        #endregion
    }
}
