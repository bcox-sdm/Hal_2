using Common.Events;
using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Support.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;
using LogManager = NLog.LogManager;

namespace Essentium3D.Hse.Models
{
    public abstract class HseBase : ProductBase, IBuilder, IHse, ICnc, IMachine, IAgitoProduct, IDescribe
    {

        #region Members

        /// Imported from ProductBase
        protected List<HseToolheadBase> _toolHeads = new List<HseToolheadBase>(); //TODOL Replace with unbox of ToolHeads as HseToolHeadBase
        protected Register _enableDynamicJogLimits;
        protected Register _safeToolHeadDistance;
        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected HseToolheadBase _currentToolhead => _toolHeads[ActiveToolHeadId];

        // Original from HSEBase
        protected AgitoMonitor _statusMonitor;
        protected AgitoMonitor _alarmsMonitor;
        private HseEventArgs _latchNonCriticalError;
        private HseEventArgs _latchCriticalError;
        protected List<Messenger> _messengers;
        protected List<Controller> _controllers;
        protected double[] _jamTimerStart = new double[] { 0, 0 };
        protected ManualResetEvent _mre = new ManualResetEvent(true);
        protected GcodeSegmentStreamerBase _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;
        protected StatusSettings _statusSettings;
        protected EventSettingsCommon _eventSettingsCommon;
        public InitEventProcessor MachineMaker;

        /// <summary>
        /// Set key to all possible errors for this model
        /// Set value to the summation of all printer states that should lead to a critical error
        /// </summary>
        private Dictionary<HseEvents, MainState> CriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY | MainState.MAINTENANCE | MainState.PAUSED) },
            {HseEvents.AXES_NON_CRITICAL_ERROR, MainState.UNKNOWN},
            {HseEvents.USER_PROGRAM_ERROR, PrinterStates.AllStates & ~(MainState.DISCONNECTED)},
            {HseEvents.COMMUNICATION, PrinterStates.AllStates & ~(MainState.PAUSED)},
            {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
            {HseEvents.SOFTWARE_ERROR, MainState.UNKNOWN },
            {HseEvents.TOUCHSENSOR_ERROR, MainState.UNKNOWN},
            {HseEvents.FILAMENT_RUNOUT, MainState.UNKNOWN},
            {HseEvents.THERMAL_RUNAWAY, PrinterStates.AllStates & ~(MainState.MAINTENANCE) },
            {HseEvents.FILAMENT_LOAD_TIMEOUT, MainState.UNKNOWN},
            {HseEvents.AXES_CALIBRATION_ERROR, MainState.UNKNOWN},
        };

        #endregion Members

        #region Builder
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


        public void CreateGcodes()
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
            var M109 = new Mcode109(_toolHeads);
            var M140 = new Mcode140();
            var M141 = new Mcode141();
            var M190 = new Mcode190();
            var M191 = new Mcode191();
            var M205 = new Mcode205();
            var M400 = new Mcode400(_toolHeads);
            var M420 = new Mcode420();
            var M900 = new Mcode900();
            // Add base mcodes to dictionary
            Codes.Add("M104", M104);
            Codes.Add("M106", M106);
            Codes.Add("M109", M109);
            Codes.Add("M140", M140);
            Codes.Add("M141", M141);
            Codes.Add("M190", M190);
            Codes.Add("M191", M191);
            Codes.Add("M205", M205);
            Codes.Add("M400", M400);
            Codes.Add("M420", M420);
            Codes.Add("M900", M900);

            // Add common peripheral codes here. 
            PeripheralMCode.Add(106, M106);
            PeripheralMCode.Add(140, M140);
            PeripheralMCode.Add(141, M141);
            PeripheralMCode.Add(190, M190);
            PeripheralMCode.Add(191, M191);
        }

        public void CreateStatus()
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
        #endregion Builder

        #region Hse
        public int ActiveToolHeadId { get; set; }
        public List<IHsehead> ToolHeads { get; private set; }
        new public IHsehead CurrentToolHead => _currentToolhead; //TODO: Remove Local
        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public IBedSettings BedSettings { get; set; }

        public abstract bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public abstract bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);

        /// <summary>
        /// UserParameters
        /// </summary>
        public UserSettingsCommon UserSettings { get; set; }
        //TODO: Move Park Code to here if is generic
        public abstract void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolStatus> ToolHeadStatusList { get; protected set; } = new List<IToolStatus>();


        #endregion

        #region Cnc
        public double Feedrate => GetFeedRate();
        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICncStatus CNCStatus { get; protected set; }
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
        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CncSettingsCommon CncSettings { get; set; }
        public virtual string ConfigFilePath { get; }
        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public abstract double PrintProgress { get; }
        public abstract long PrintTotalLines { get; }
        public abstract long PrintCurrentLine { get; }
        public bool IsCnCRunning => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;
        public bool IsCNCPaused => Controller101.CNCA.IsPaused;
        public abstract bool StepMode { get; set; }
        public abstract int FeedrateOverride { get; set; }

        public virtual void AbortCNC()
        {
            Controller101.CNCA.Abort();
        }

        public virtual void StopCNC()
        {
            Controller101.CNCA.StopCNC();
        }

        public virtual void PauseCNC()
        {
            Controller101.CNCA.Pause();
        }

        public virtual void ResumeCNC()
        {
            Controller101.CNCA.Unpause();
        }

        public virtual void DoStepCNC()
        {
            Controller101.CNCA.DoStep();
        }

        public abstract void StartCNC();

        public abstract void RestartCNC();
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public virtual bool FillBuffer(int initialLoadCount = 0)
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                var logger = LogManager.GetCurrentClassLogger();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller101.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = initialLoadCount > 0 ? freeMemory : 0;

                    initialLoadCount = Math.Min(initialLoadCount, initialFreeMemory);

                    while (freeMemory > (initialFreeMemory - initialLoadCount + nextMemory) && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted || IsPaused)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                               ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                               _gcodeSegmentStreamer.SegmentAvailable())
                        {
                            CNCSegment seg = _gcodeSegmentStreamer.GetSegment();
                            subSegments.Add(seg);
                            usedMemory += seg.Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            if (_gcodeSegmentStreamer.SegmentAvailable())
                                nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                             AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }

                        if (subSegments.Count > 0)
                        {
                            foreach (CNCSegment subSegment in subSegments)
                            {

                                logger.WithProperties(new[] { new KeyValuePair<string, object>("Segmentid", subSegment.SegmentID), new KeyValuePair<string, object>("CodeLine", subSegment.GcodeLine), new KeyValuePair<string, object>("File", FileName) }).Trace(string.Format(subSegment.Description));
                            }
                            Controller101.CNCA.PushMultipleSegments(subSegments, AgitoSettings.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (_gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller101.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteInfo(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                        Thread.Sleep(5);
                    }
                }
                catch (Exception ex)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SOFTWARE_ERROR,
                                              Common.Events.ModelNameConversions.Controller(0),
                                              "Error procesing the file please review it"));
                    Logger.WriteError($"Error downloading segments: \n{ex.Message}");
                }
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public virtual string ReportPrintProgress()
        {
            try
            {
                return $"Printing Segment: {CNCStatus.InMotionId.RawValue} / " +
                       $"Last Loaded Segment {CNCStatus.LastInBufferId.RawValue} :: " +
                       $"Printing Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.RawValue)} / " +
                       $"Last Load Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.LastInBufferId.RawValue)} / " +
                       $"Total Gcode {_gcodeTotal}";
            }
            catch (Exception ex)
            {
                Logger.WriteError("Exception on Report Print Progress: " + ex.Message);
                return "Error on Print Progress";
            }
        }

        public virtual void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (HseToolheadBase t in _toolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(t.Heater.Setpoint);
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z0.Position} H{t.Heater.Setpoint}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }
        #endregion Cnc

        #region Machine.Properties
        public bool IsConnected
        {
            get
            {
                var connected = true;
                Controllers.ForEach(c => connected &= c.IsConnected);
                return connected;
            }
        }
        private bool _IsAborted;
        public bool IsAborted
        {
            get { return _IsAborted; }
            set
            {
                if (_IsAborted != value)
                {
                    _IsAborted = value;
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = value }));
                }
            }
        }
        public bool IsMoving
        {
            get
            {
                var flag = false;
                _toolHeads.ForEach(t => flag |= t.IsInMotion);
                return flag;
            }
        }
        public virtual bool IsHoming
        {
            get
            {
                var isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);

                return isHoming;
            }
        }
        public double XYDistance { get => UserSettings.XYDistance; set => UserSettings.XYDistance = value; }

        public double ZDistance { get => UserSettings.ZDistance; set => UserSettings.ZDistance = value; }

        public double EDistance { get => UserSettings.EDistance; set => UserSettings.EDistance = value; }

        public double XYSpeed { get => UserSettings.XYSpeed; set => UserSettings.XYSpeed = value; }

        public double ZSpeed { get => UserSettings.ZSpeed; set => UserSettings.ZSpeed = value; }

        public double ESpeed { get => UserSettings.ESpeed; set => UserSettings.ESpeed = value; }


        #endregion

        #region Machine.Methods
        public void GroupMoveRelative(MoveRelativeCommand distances)
        {
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? ZSpeed : distances.ZSpeed);
        }
        public abstract bool DownloadConfigurations();
        public abstract bool EnableHighVoltage();
        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public abstract void CheckSystem();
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
        public abstract bool HomeAll();
        public virtual void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
        }
        /// <summary>
        /// Download Configurations, Enable High Voltage, then Commutates Axes
        /// </summary>
        public void PrepareMachine()
        {
            var downloaded = DownloadConfigurations();
            var enabled = EnableHighVoltage();

            if (enabled)
            {
                var commutated = CommutateMainAxes();
            }
        }
        public virtual void EnableAll()
        {
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
            Heaters.ForEach(h => h.Enable());
        }
        /// <summary>
        /// Reset all axes
        /// </summary>
        public virtual void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = Heaters.Select(h => h.IsEnabled).ToList();
            Heaters.ForEach(a => a.Reset());
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                if (!b)
                {
                    agitoHeater.Enable = false;
                }
            }
        }

        public virtual bool GetAxisFault()
        {

            bool axisFault = MainAxes.Any(a => !a.NoFault);
            bool heaterFault = Heaters.Any(a => !a.NoFault);

            return axisFault || heaterFault;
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
        public abstract void SetHomePositions();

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
        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controllers.Any(c => c.AxesError);

        public abstract void Recover();
        public abstract void ResetLatchedErrors();
        #endregion

        #region Machine.MachineStatus
        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopStatusMonitor()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
        }

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public void StartStatusMonitor()
        {
            _statusMonitor.Start();
            _alarmsMonitor.Start();
        }
        #endregion MachineStatus

        #region Machine.EventHandler
        public string Location { get; set; }
        public string EventMessage { get; set; }
        public virtual void RaiseHseEvent(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
        }
        #endregion EventHandler

        #region AgitoProduct

        /// <summary>
        /// AgitoParameters
        /// </summary>
        public AgitoSettings AgitoSettings { get; set; }
        public virtual string ReportExtruderRegisters(int extruderId = 0)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"UserMode: {Extruders[extruderId].UserMode} | ");
            sb.Append($"IsInMotion: {Extruders[extruderId].IsInMotion} | ");
            sb.Append($"MotionMode: {Extruders[extruderId].MotionMode} | ");
            sb.Append($"Sync_Enabled: {Messenger101.GetRegister<int>(Extruders[extruderId].CncSynchronizationEnabled.ToString())} | ");
            sb.Append($"Ratio: {Messenger101.GetRegister<int>(Extruders[extruderId].CncRatio.ToString())} | ");
            sb.Append($"kValue: {Messenger101.GetRegister<int>(Extruders[extruderId].CncKValue.ToString())} | ");
            sb.Append($"Speed: {Extruders[extruderId].Velocity} |");
            return sb.ToString();
        }
        public virtual bool ResetControllerPrograms()
        {
            foreach (Controller cntr in Controllers)
            {
                cntr.UPManager.HaltAll();
                cntr.UPManager.ResetAll();
                cntr.UPManager.RunMainTask();
            }
            Task task = Task.Run(() =>
            {
                while (Controllers.Any(c => c.UPManager.ProgStat[1] == Essentium3D.Agito.Domain.ThreadState.Halted))
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds(EventSettings.TimeOut_ResetPrograms)))
            {
                return true;
            }
            else
            {
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.USER_PROGRAM_ERROR, ModelNames.Controller0, "Reset Programs Timeout"));
                return false;
            }
        }
        public virtual void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            Controllers.ForEach(c => {axes.AddRange(c.AxesList) });
            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }
        public abstract bool CommutateMainAxes();
        #endregion


        //TODO: Arreglar lo que sigue

        #region Methods ProductBase
        public abstract void AbortCalibrationRoutine();
        public abstract void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        public abstract void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        public abstract List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true);

        #endregion Methods

        #region Private HseCommon
        /// <summary>
        /// Returns true if error is found on routine result
        /// </summary>
        /// <param name="result"></param>
        /// <param name="location"></param>
        protected bool CheckTouchSensorError(TouchRoutineResult result, string TouchStep)
        {
            switch (result)
            {
                case TouchRoutineResult.Successful:
                    Logger.WriteInfo($"Sample: {GetTouchSample()}");
                    return false;
                default:
                    AbortAll();
                    var message = $"{TouchStep}: Touch Routine T{ActiveToolHeadId} {result.ToString()}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.Calibrations, message));
                    Z0.MinPositionLimit = Z0.InitialConfiguration.MinPositionLimit;
                    return true;
            }
        }

        #endregion Private

        #region Public HseCommon
        /// <summary>
        /// Essentium Firmware version is hardcoded on three registers, this function is in charge of the Extrusion synchronization
        /// </summary>
        /// <returns></returns>
        public Version GetEssentiumFirmwareVersion()
        {
            var major = Messenger101.GetRegister<int>(RegistersCommon.MAJOR);
            var minor = Messenger101.GetRegister<int>(RegistersCommon.MINOR);
            var patch = Messenger101.GetRegister<int>(RegistersCommon.PATCH);
            return new Version(major, minor, patch);
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        public abstract TopoState GetTopoState();

        public abstract void SetTopoState(TopoState state);

        #endregion Public

        #region Properties HseCommon
        public override TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }
        public abstract HardwareCollection HardwareDevices { get; }


        #endregion Properties

        #region Properties HSEProductBase

        public IBedMapSettings BedMapSettings { get; set; }
        public IBedMapResultSettings BedMapResults { get; set; }

        public abstract TopoState TopoEnable { get; set; }
        public abstract double DynamicZOffset { get; set; }
        public abstract double TopoDisipationDistance { get; set; }
        #endregion Properties

        #region Properties ProductBase

        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        protected List<Controller> Controllers { get; set; }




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
        /// T0 Heater
        /// </summary>
        protected AgitoHeater H0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected HseToolheadBase T0 { get; set; }
        /// <summary>
        /// Agito Controller #0
        /// </summary>

        public Controller Controller101 { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        protected List<Axis> Controller101Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        protected Messenger Messenger101 { get; set; }

        /// <summary>
        /// List of axes for axis calibration
        /// </summary>
        protected List<AgitoMainAxis> CalibrationAxes { get; set; }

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





        public bool IsChecking { get; protected set; }

        public virtual bool IsHomeSuccessful => _toolHeads.All(t => t.IsHomeSuccessful);
        //{
        //    get
        //    {
        //        var isHomeSuccessful = true;
        //        _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);

        //        return isHomeSuccessful;
        //    }
        //}

        #endregion Properties

        #region ProductBase Methods





        private double GetFeedRate()
        {
            if (IsCnCRunning)
            {
                return Controller101.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller101.CNCA.DPosRef);
            }

            return _currentToolhead.Speed;
        }




        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
        {
            // Alexie - Need to make a change to .MinPositionLimit (and max) those properties read/write from the controller
            //          They do not actually return the config values. 

            foreach (var th in _toolHeads)
            {
                if (th.ID == 0)
                {
                    th.X.SetPositionLimits((th.X as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.X as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                    th.Y.SetPositionLimits((th.Y as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.Y as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                }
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
            Z0.SetPositionLimits(zBedMinPosition + zLimitOffset, ToolHeads[0].Z.HomePosition + zLimitOffset);
            //Z0.Enable();
        }




        



        





        #endregion



        #region Properties

        new public List<IHsehead> Toolheads { get; set; }
        public virtual bool IsPaused { get; set; }
        public List<IToolAlarm> ToolHeadAlarmsList { get; } = new List<IToolAlarm>();
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public EventSettingsCommon EventSettings { get; set; }
        public static HseEvents DisableEvents { get; set; }

        public Dictionary<string, ICode> Codes { get; set; }
        public Dictionary<int, McodeBase> PeripheralMCode { get; set; } = new Dictionary<int, McodeBase>();
        public Dictionary<int, PeripheralRegister> PeripheralMcodeRegisters { get; set; } // DEPRICATED, replaced by PeripheralMCode used in the HAL. TODO: delete references.
        public Version MinFirmwareVersion { get; set; }
        public Version MinUserProgramVersion { get; set; }


        #endregion Properties

        #region Constructor

        public HseBase()
        {
            var EventContainers = new List<Type>() { typeof(CommonEvents) };
            MachineMaker = new InitEventProcessor("HseBase", EventContainers);

            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ResetEventLatchHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
            GatedEventBase.Subscribe(CommonEvents.TerminateMachine, TerminateMachineHandler);
        }

        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public


        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;

        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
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
        }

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
        }

        protected virtual void StatusMonitor_OnCycleEnded()
        {

        }

        protected abstract void CreatePeripheralStatus();


        public override void Connect()
        {
            bool successful = true;
            for (int i = 0; i < Controllers.Count; i++)
            {
                successful = successful ? Controllers[i].Connect() : false;
                if (!successful)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION,
                                                Common.Events.ModelNameConversions.Controller(i),
                                                "Not possible to Connect, Check connection and configuration"));
                }
            }
            if (successful)
            {
                if (EventSettings.EnableVersionCheck)
                {
                    Logger.WriteInfo("\n***** Checking Versions ****");
                    ValidateVersions();
                }
                StartStatusMonitor();
            }
            else
            {
                Disconnect();
                throw new Exception("Not possible to Connect, Check connection and configuration");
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
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CRITICAL_ERRORS, ModelNameConversions.CNC(axis.CNCName), "Missing Commutation"));
                }
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CRITICAL_ERRORS, ModelNameConversions.CNC(axis.CNCName), $"{AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt)}"));
                }
            }
            IsChecking = false;
        }

        public abstract string ReportVendorSpecificError();

        public override void ResetLatchedErrors()
        {
            IsAborted = false;
            ClearLatchedErrors();
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch));
        }


        public void HseEventHandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs Args)
        {
            lock (this)
            {
                // Triage error, modify args and post or ignore event
                if (Args.Severity == ErrorSeverity.Critical)
                {
                    if (_latchCriticalError == null)
                    {
                        _latchCriticalError = Args;
                    }
                    else
                        return;                                     // swallow errors if already latched
                }
                //else if (Args.Severity == ErrorSeverity.NonCritical)
                //{
                //    if (_latchNonCriticalError == null)
                //    {
                //        _latchNonCriticalError = Args;
                //    }
                //}
            }
            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, Args));
        }

        public void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents = HseEvents.NO_EVENT;
        }

        public void TerminateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler, Sender: {Sender.Describe()}");
            Disconnect();
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateHandler Finished Disconnect");
        }

        public void TerminateMachineHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler, Sender: {Sender.Describe()}");
            MachineMaker.Shutdown(false);
            System.Diagnostics.Debug.WriteLine($"HseBase TerminateMachineHandler Finished");
        }

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public override void Disconnect()
        {
            _statusMonitor?.Stop();
            _alarmsMonitor?.Stop();

            base.Disconnect();
            System.Diagnostics.Debug.WriteLine("HseBase disconnect");
        }

        public bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false)
        {
            // default to active toolhead
            toolhead = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;
            double standbyTemp = UserSettings.ToolheadStandbyTemps[toolhead];

            double temp = (ToolHeads[toolhead] as HseToolheadBase).Heater.Temperature;
            double setpoint = (ToolHeads[toolhead] as HseToolheadBase).Heater.Setpoint;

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

        public virtual void StartDataLogging()
        {

        }

        public virtual void StopDataLogging()
        {
            Controller101.DataLogger.StopUploadTimer();
        }

        public virtual void OpenLatestDataLog()
        {
            Process.Start(UserSettings.DefaultTextEditor, $"{Controller101.DataLogger.LogFilePath}{Controller101.DataLogger.LogFileName}");
        }

       




        public virtual double GetTouchSample(int toolHead = -1)
        {
            HseToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString())) + currentToolhead.TriggerDistance;
        }

        public virtual double GetTouchSampleWithoutTriggerDist(int toolHead = -1)
        {
            HseToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString()));
        }


        public abstract void CalibrateAxesMaxLimit();

         #endregion Public

        #region IDescribe

        public string Describe(string Preface = "")
        {
            return GetType().ToString();
        }

        #endregion IDescribe

        #region Protected

        public virtual void ClearLatchedErrors()
        {
            _latchNonCriticalError = null;
            _latchCriticalError = null;
        }

        #endregion Public

        #region Protected

        protected MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        protected void ValidateVersions()
        {
            for (int i = 0; i < ControllerAlarmList.Count; i++)
            {
                Logger.WriteInfo($"Checking Controller with IP: {ControllerAlarmList[i].ID} ");
                if (ControllerAlarmList[i].CheckFirmwareVersion() < 0)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                ControllerAlarmList[i].ModelName,
                                                $"Firmware needs to be upgraded to {MinFirmwareVersion}"));
                    Logger.WriteError("Firmware Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckFirmwareVersion() == 0)
                    {
                        Logger.WriteInfo("Firmware Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckFirmwareVersion() > 0)
                    {
                        Logger.WriteInfo("Firmware Version: Newer than expected");
                    }
                }
                if (ControllerAlarmList[i].CheckUserProgramVersion() < 0)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                ControllerAlarmList[i].ModelName,
                                                $"UP version needs to be upgraded to {MinUserProgramVersion}"));
                    Logger.WriteError("User Program Version: Older than expected or error parsing version");
                }
                else
                {
                    if (ControllerAlarmList[i].CheckUserProgramVersion() == 0)
                    {
                        Logger.WriteInfo("User Program Version: OK");
                    }
                    if (ControllerAlarmList[i].CheckUserProgramVersion() > 0)
                    {
                        Logger.WriteInfo("User Program Version: Newer than expected");
                    }
                }
            }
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
