using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.IOBoard.IOBoardLib.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NLog.Fluent;
using NLog;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;
using log4net;
using LogManager = NLog.LogManager;

namespace Essentium3D.Hse.Models
{
    [Flags]
    public enum HseEvents
    {
        NO_EVENT = (1 << 0),
        USER_ABORT = (1 << 1),
        E_STOP = (1 << 2),
        SAFETY_SYSTEM = (1 << 3),
        FUSE_ERROR = (1 << 4),
        HOZZLE_SAFETY_BOARD = (1 << 5),
        ABL_TOUCH_SENSOR = (1 << 6),
        ABL_ITERATIONS = (1 << 7),
        COMMUNICATION = (1 << 8),
        VACUUM_BED_PRESSURE = (1 << 9),
        AXES_CRITICAL_ERRORS = (1 << 10),
        AXES_NON_CRITICAL_ERROR = (1 << 11),
        SOFTWARE_ERROR = (1 << 12),
        SYNC_AXES_ERROR = (1 << 13),
        USER_PROGRAM_ERROR = (1 << 14),
        EXTRUDER_CURRENT_SATURATION = (1 << 15),
        EXTRUDER_JAM_DETECTION = (1 << 16),
        HOME_ERROR = (1 << 17),
        TOUCHSENSOR_ERROR = (1 << 18),
        AMPLIFIER_OVERHEAT = (1 << 19),
        AXES_CALIBRATION_ERROR = (1 << 20),
        FILAMENT_RUNOUT = (1 << 21),
        FILAMENT_LOAD_TIMEOUT = (1 << 22),
        FILAMENT_UNLOAD_TIMEOUT = (1 << 23),
        THERMAL_RUNAWAY = (1 << 24),
        SMARTFEEDER_TORQUE_ERROR = (1 << 25),
        CANISTER_OPEN = (1 << 26),
        FILAMENT_LOAD_ERROR = (1 << 27),
        FILAMENT_UNLOAD_ERROR = (1 << 28),
        ROUTINE_ERROR = (1 << 29),
    }
    public abstract class HseBase : HseProductBase, IHse, IDescribe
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

        protected InitEventProcessor initEventProcessor;
        public List<Type> EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };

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

        #region Properties

        public virtual bool IsPaused { get; set; }
        public List<IToolAlarm> ToolHeadAlarmsList { get; } = new List<IToolAlarm>();
        public List<IControllerAlarm> ControllerAlarmList { get; } = new List<IControllerAlarm>();
        public EventSettingsCommon EventSettings { get; set; }
        public static HseEvents DisableEvents { get; set; }
        public string Location { get; set; }
        public string EventMessage { get; set; }
        public Dictionary<string, ICode> Codes { get; set; }
        public Dictionary<int, Mcode> PeripheralMCode { get; set; } = new Dictionary<int, Mcode>();
        public Dictionary<int, PeripheralRegister> PeripheralMcodeRegisters { get; set; } // DEPRICATED, replaced by PeripheralMCode used in the HAL. TODO: delete references.
        public Version MinFirmwareVersion { get; set; }
        public Version MinUserProgramVersion { get; set; }
        public abstract ON_OFF StepMode { get; set; }
        public abstract int FeedrateOverride { get; set; }

        #endregion Properties

        #region Constructor

        public HseBase()
        {
            _log = log4net.LogManager.GetLogger(Describe());

            var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            initEventProcessor = new InitEventProcessor("HseBase", EventContainers);

            //AppEvents.HseEvent.Event += HseEventHandler; we wont use this event hen hsbase will be out of this class
            AppEvents.PrinterState.Event += PrinterStateHandler;
            AppEvents.ResetEventLatch.Event += ResetEventLatchHandler;
            CommonEvents.Terminate.Event += TerminateHandler;
            CommonEvents.TerminateMachine.Event += TerminateMachineHandler;
        }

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

        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;

        /// <summary>
        /// Main function to validate system and create Alarms
        /// </summary>
        protected virtual void CheckAlarms()
        {
            TaskEvent Task = null;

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
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.USER_PROGRAM_ERROR,
                                                                                    controller.ModelName, ""), Task);
                }

                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    DoOneEvent(HseEvents.COMMUNICATION, controller.ModelName, $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.COMMUNICATION) != 0)
                {
                    ReportedEvents &= ~HseEvents.COMMUNICATION;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.COMMUNICATION,
                                                                                    controller.ModelName, ""), Task);
                }

            }

            if (Task != null)
            {
                CommonEvents.Processor.AddTask(Task);
            }
        }

        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task)
        {
            if (!DisableEvents.HasFlag(EventToDo))               // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    MainState ApplicableCriticalStates = PrinterStates.AllStates;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableCriticalStates);

                    ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;

                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
                }
            }
        }

        protected virtual void StatusMonitor_OnCycleEnded()
        {

        }

        public abstract bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public abstract bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);
        protected abstract void CreatePeripheralStatus();

        public override void CreateStatus()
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
                var controllerAlarm = new AgitoControllerAlarms(CommonApp.ModelNameConversions.Controller(i), Controllers[i], controllerWareVersions);

                ControllerAlarmList.Add(controllerAlarm);

                _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }

        public override void Connect()
        {
            bool successful = true;
            for (int i = 0; i < Controllers.Count; i++)
            {
                successful = successful ? Controllers[i].Connect() : false;
                if (!successful)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION,
                                                CommonApp.ModelNameConversions.Controller(i),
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
            CommonEvents.Processor.DoTask(new TaskEvent(this, AppEvents.ResetEventLatch));
        }

        public virtual void RaiseHseEvent(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HseEvent, Args));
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
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, Args));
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
            initEventProcessor.Shutdown(false);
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

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public override void StopStatusMonitor()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
        }

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public override void StartStatusMonitor()
        {
            _statusMonitor.Start();
            _alarmsMonitor.Start();
        }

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
        /// Returns involved toolheads on a gcode file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolheadsOnGcode(string gcode)
        {
            var involvedToolheads = new List<int>();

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
                    if (s.StartsWith("T0") && !involvedToolheads.Contains(0))
                    {
                        if (!involvedToolheads.Contains(0))
                        {
                            involvedToolheads.Add(0);
                        }
                    }
                    if (s.StartsWith("T1") && !involvedToolheads.Contains(1))
                    {
                        if (!involvedToolheads.Contains(1))
                        {
                            involvedToolheads.Add(1);
                        }
                    }
                }
            }
            return involvedToolheads;

        }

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
                            foreach ( CNCSegment subSegment in subSegments)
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
                                              CommonApp.ModelNameConversions.Controller(0),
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
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(GetHeaterSetPoint(t.GetId()));
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z0.Position} H{GetHeaterSetPoint((int)t.ID)}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }

        public virtual double GetTouchSample(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString())) + currentToolhead.TriggerDistance;
        }

        public virtual double GetTouchSampleWithoutTriggerDist(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString()));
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

        public abstract void CalibrateAxesMaxLimit();

        public abstract bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);

        public abstract bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        #endregion Public

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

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
