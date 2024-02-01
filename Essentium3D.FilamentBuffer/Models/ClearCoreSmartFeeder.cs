using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Models;
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Interfaces;
using System.Net;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using NLog;
using Google.Protobuf.WellKnownTypes;
using System;
using static Essentium3D.Hardware.Enums.FirmwareEnums;

namespace Essentium3D.SmartFeeder.Models
{
    public partial class ClearCoreSmartFeeder : DeviceBase, ISmartFeeder
    {
        #region private members

        ClearCoreClient _clearcore;
        string clearCoreMessage;
        List<CanisterStateMachine> _canisterSM = new List<CanisterStateMachine>();


        double _stepsPerMilimeter => PulsesPerMM_Numerator / PulsesPerMM_Denominator; //steps for 1 milimeter

        double[] _smallpulsesSyncMode; //Pulses accumulator
        double[] _integralValue; //Pulses accumulator
        DateTime[] _lastTime; //Time tracker for Ki calculation 
        
        System.Timers.Timer timer = new System.Timers.Timer();

        private enum EventLocalCodes
        {
            FILAMENT_RUNOUT = (1 << 21),
            FILAMENT_LOAD_TIMEOUT = (1 << 22),
            FILAMENT_UNLOAD_TIMEOUT = (1 << 23),
            THERMAL_RUNAWAY = (1 << 24),
            SMARTFEEDER_TORQUE_ERROR = (1 << 25),
            SMARTFEEDER_CLEARCORE_DISCONNECTED = (1 << 26),
            CANISTER_INITIALIZATION_FAILED = (1 << 27),
            CANISTER_INITIALIZATION_DONE = (1 << 28),
            FILAMENT_BREAKAGE_DETECTED = (1 << 29),
        }

        #endregion private members

        #region Properties
        public bool IsConnected => _clearcore?.IsConnected ?? false;
        public bool IgnoreHeadSwitch { get; }
        public IPAddress IpAddress => IPAddress.Parse(_clearcore?.IpAddress ?? "127.0.0.1");
        public int Port => _clearcore.Port;
        public int NumberOfCanisters { get; }
        public virtual double FeedSpeed { get; set; } = 40;
        public double PulsesPerMM_Numerator { get; set; } = 800;
        public double PulsesPerMM_Denominator { get; set; } = 25.73;
        public virtual Version FirmwareVersion { get; set; } = new Version("0.0.0");
        public virtual double[] Torques { get; private set; }
        public List<double>[] TorqueAverageList { get; private set; }
        public virtual int[] MotorStatus { get; private set; }

        // public virtual CanisterState[] CanisterStates { get; set; }
        public virtual bool[] PreloadSensors { get; private set; }
        public virtual bool[] ToolheadSensors { get; private set; }

        public double TorqueThreshold { get; set; } = 8; // In percentage of max torque around TorqueSetpoint
        public int RecoverySpeed { get; set; } = 1000;
        public int RecoveryMax { get; set; } = 3;
        public int[] RecoveryCount { get; set; } = new int[4];
        public bool CanHandleTorqueError { get; set; } = false;
        public bool BlockTorqueEvent { get; set; } = false;
        public bool CanRecover { get; set; } = false;

        public int ResetTimer { get; set; } = 0;

        internal static Microsoft.Extensions.Logging.ILogger Log = null;

        public bool EnableCommsDebug = false;
        #endregion

        #region Events
        public event EventHandler<int> TorqueErrorDetected;

        #endregion Events


        #region Constructors

        public ClearCoreSmartFeeder(string ipAddress, int port, int numOfCanisters, Microsoft.Extensions.Logging.ILogger log, bool ignoreHeadswitch = false) : this(ipAddress, port, numOfCanisters, ignoreHeadswitch)
        {
            Log = log;
        }

        public ClearCoreSmartFeeder(string ipAddress, int port, int numOfCanisters, bool ignoreHeadswitch = false)
        {
            if (Log is null)
            {
                // Create an instance of Microsoft.Extension.Logging.ILoggerFactory
                var loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.AddNLog();  // Add NLog to the logging pipeline
                });

                //Now We configure the logs in a upper level not here
                //NLog.LogManager.Setup().LoadConfiguration(builder =>
                //{
                //    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info).WriteToConsole();
                //    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Debug).WriteToFile(fileName: "SmartFeederLogger.txt");
                //    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Trace).WriteToFile(fileName: "SmartFeederLogTrace.txt");
                //});

                // Set the logger factory as the default logger factory
                Log = loggerFactory.CreateLogger<ClearCoreSmartFeeder>();
            }

            _clearcore = new ClearCoreClient(ipAddress, port);
            _clearcore.DataReceived += DataReceived;
            clearCoreMessage = "";
            IgnoreHeadSwitch = ignoreHeadswitch;
            NumberOfCanisters = numOfCanisters;

            // Initialize Statuses
            //CanisterStates = new CanisterState[NumberOfCanisters]; 
            Torques = new double[NumberOfCanisters];
            TorqueSetPoint = new double[NumberOfCanisters];
            MotorStatus = new int[NumberOfCanisters];
            PreloadSensors = new bool[NumberOfCanisters];
            ToolheadSensors = new bool[2];
            _smallpulsesSyncMode = new double[NumberOfCanisters];
            _integralValue = new double[NumberOfCanisters];
            _lastTime = new DateTime[NumberOfCanisters];

            // Setting up Timer
            timer.Interval = 5000;
            timer.Elapsed += OnTimedEvent;
            timer.AutoReset = true;
            timer.Enabled = false;

            // Subscribe to eventHandler
            GatedEventBase.Subscribe(CommonEvents.ExtruderPosition, ExtruderPositionHandler);

            TorqueAverageList = new List<double>[NumberOfCanisters];
            _canisterSM = new List<CanisterStateMachine>();
            for (int i = 0; i < NumberOfCanisters; i++)
            {
                var state = PreloadSensors[i] ? CanisterState.Preloaded : CanisterState.Empty;
                _canisterSM.Add(new CanisterStateMachine(i, GetPreloadSensor, GetHeadSwitch, ref state));
                _canisterSM.Last().IgnoreHeadSwitch = IgnoreHeadSwitch;

                TorqueAverageList[i] = new List<double>();
                TorqueSetPoint[i] = 8.0;

            }

            // Create uni log file name for torque control logger
            _logName = DateTime.Now.ToString("MM_dd_HH_mm_") + _logName;
            _startTime = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
        }

        #endregion Constructors

        #region EventHandlers

        Queue<string> _receivedMessages = new Queue<string>();
        private bool disposedValue;

        private void DataReceived(object? sender, string dataRead)
        {
            // Create new thread for every event
            // https://www.codeproject.com/Articles/5341837/Asynchronous-Events-in-Csharp
            Task.Factory.StartNew(
            () =>
            {
                try
                {
                    if(EnableCommsDebug)
                        Log.LogTrace(dataRead);

                    if (string.IsNullOrEmpty(dataRead))
                        return;

                    // Check case of multiple responses
                    var responses = dataRead.Split('&').ToList();
                    foreach (var msg in responses)
                    {
                        if (string.IsNullOrEmpty(msg)) continue;
                        // Validate message
                        var responseMsg = ResponseMessage.ValidResponseMessage(msg, ValidateModuleId);
                        if (responseMsg == null)
                            return;

                        switch (responseMsg.Response)
                        {
                            case Response.VERSION:
                                FirmwareVersion = new Version(responseMsg.Parameters[0], responseMsg.Parameters[1], responseMsg.Parameters[2]);
                                break;
                            case Response.TORQUE:
                                SetTorquesValue(responseMsg.ModuleId, (double)(responseMsg.Parameters[0] / 100.0));

                                // Check Torque Error
                                if (Math.Abs(Torques[responseMsg.ModuleId] - TorqueSetPoint[responseMsg.ModuleId]) >= TorqueThreshold & CanHandleTorqueError)
                                {
                                    CanHandleTorqueError = false;

                                    Stop(responseMsg.ModuleId);

                                    if (!BlockTorqueEvent)
                                    {
                                        OnTorqueErrorDetected(responseMsg.ModuleId);

                                        HseEventArgs torqueErrorInfo = new HseEventArgs(ErrorSeverity.NonCritical,
                                                                                        (uint)EventLocalCodes.SMARTFEEDER_TORQUE_ERROR,
                                                                                        ModelNameFromCanisterNumber(responseMsg.ModuleId),
                                                                                        $"Canister {responseMsg.ModuleId} torque has exceeded threshold {TorqueThreshold}%");
                                        CommonEvents.Processor.AddTask(HseEventArgs.Task(this, torqueErrorInfo));

                                    }
                                }

                                // Add Torque values while loading. Get Average for a Canister.
                                if (_canisterSM[responseMsg.ModuleId].State == CanisterState.Loading)
                                {
                                    TorqueAverageList[responseMsg.ModuleId].Add(Torques[responseMsg.ModuleId]);
                                    UpdateTorqueAverage(responseMsg.ModuleId);
                                }

                                break;
                            case Response.STATUS:
                                for (int i = 0; i < NumberOfCanisters; i++)
                                {
                                    int lastValue = MotorStatus[i];
                                    MotorStatus[i] = responseMsg.Parameters[i];
                                    if (MotorStatus[i] != lastValue)
                                    {
                                        CommonEvents.Processor.AddTask(new TaskEvent<IntIntArgs>(this, CommonEvents.CanisterVendorState, new IntIntArgs() { I = i, I2 = MotorStatus[i] }));
                                    }
                                }
                                ResetTimer = 0;
                                break;
                            case Response.PRELOADED:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.Preload))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Preload);
                                }
                                SetPreloadSensorValue(responseMsg.ModuleId, true);
                                break;
                            case Response.HEADSWITCH_PRESSED:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.LoadDone))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.LoadDone);
                                    Stop(responseMsg.ModuleId);
                                }
                                SetHeadSensorValue(responseMsg.ModuleId / 2, true);
                                Log.LogInformation($"HeadSwitch Pressed: {responseMsg.ModuleId}");
                                break;
                            case Response.RUNOUT:
                                var args = new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventLocalCodes.FILAMENT_RUNOUT,
                                                            ModelNameFromCanisterNumber(responseMsg.ModuleId),
                                                            $"Filament Runout on Canister {responseMsg.ModuleId}");
                                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, args));
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Runout);
                                SetPreloadSensorValue(responseMsg.ModuleId, false);
                                Task.Run(() =>
                                {
                                    Stop(responseMsg.ModuleId);
                                });
                                break;
                            case Response.LOADING:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Load);
                                break;
                            case Response.LOAD_DONE:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.LoadDone))  //Check if is unloading
                                {
                                    UpdateTorqueSetPoint(responseMsg.ModuleId);
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.LoadDone);
                                    Stop(responseMsg.ModuleId);
                                }
                                break;
                            case Response.INVALID_LOAD:
                                Log.LogError($"Invalid Load command to canister: {responseMsg.ModuleId}");
                                break;
                            case Response.UNLOADING:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Unload);
                                break;
                            case Response.UNLOAD_DONE:
                                int canisterNum = responseMsg.ModuleId;
                                if (_canisterSM[canisterNum].CanFire(CanisterTriggers.UnloadDone))  //Check if is unloading
                                {
                                    _canisterSM[canisterNum].Fire(CanisterTriggers.UnloadDone);

                                    Task.Run(() =>
                                    {
                                        Task.Delay(1000).Wait();
                                        Stop(canisterNum);
                                    });

                                }
                                SetPreloadSensorValue(responseMsg.ModuleId, false);
                                break;
                            case Response.INVALID_UNLOAD:
                                Log.LogError($"Invalid Unload command to canister: {responseMsg.ModuleId}");
                                break;
                            case Response.INVALID_MOVE_STEPS:
                                Log.LogError($"Invalid Move Steps command to canister: {responseMsg.ModuleId}");
                                break;
                            case Response.STOPPED:
                                if (_canisterSM[responseMsg.ModuleId].State == CanisterState.Loading)
                                    UpdateTorqueSetPoint(responseMsg.ModuleId);
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Stop);
                                break;
                            case Response.LOAD_TIMEOUT:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Abort);
                                Log.LogError($"Load Timeout on canister: {responseMsg.ModuleId}");
                                break;
                            case Response.UNLOAD_TIMEOUT:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Abort);
                                Log.LogError($"Unload Timeout on canister: {responseMsg.ModuleId}");
                                break;
                            case Response.PRELOAD_SENSOR:
                                SetPreloadSensorValue(responseMsg.ModuleId, responseMsg.Parameters[0] > 0);
                                var state = _canisterSM[responseMsg.ModuleId].State;
                                if (PreloadSensors[responseMsg.ModuleId] && _canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.Preload))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Preload);
                                }
                                break;
                            case Response.HEADSWITCH:
                                SetHeadSensorValue(responseMsg.ModuleId / 2, responseMsg.Parameters[0] != 0);
                                break;
                            case Response.JOGGING:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Jog);
                                break;
                            case Response.MOTOR_RESET_ERROR:
                                //_canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Abort);
                                break;
                            case Response.MOTOR_RESET_OK:
                                //_canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Reset);
                                break;
                            case Response.FILAMENT_BREAKAGE_ERROR:
                                var hseArgs = new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventLocalCodes.FILAMENT_BREAKAGE_DETECTED,
                                ModelNameFromCanisterNumber(responseMsg.ModuleId),
                                $"Filament Breakage Detected on Canister {responseMsg.ModuleId}");
                                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, hseArgs));
                                break;
                            default:
                                break;
                        }

                    }
                }
                catch (Exception ex)
                {
                    Log.LogError(ex.Message);
                }
            });


        }

        #endregion

        #region Methods

        #region Public

        /// <summary>
        /// Initialize routine for canister SM
        /// </summary>
        public void InitializeCanisters()
        {
            for (int i = 0; i < NumberOfCanisters; i++)
            {
                if (_clearcore.IsConnected)
                {
                    _UpdateHeadSwitch(i);
                    _UpdatePreloadSensor(i);
                }
                var state = PreloadSensors[i] ? CanisterState.Preloaded : CanisterState.Empty;
                _canisterSM[i] = new CanisterStateMachine(i, GetPreloadSensor, GetHeadSwitch, ref state);
                _canisterSM[i].IgnoreHeadSwitch = IgnoreHeadSwitch;
            }

            //Triage States
            if (_clearcore.IsConnected)
            {
                var failedTools = new List<string>();
                for (int i = 0; i < 2; i++) // Iterate through toolheads
                {

                    if (ToolheadSensors[i] && !PreloadSensors[2 * i] && !PreloadSensors[2 * i + 1])// there is filament in head but non of the canister are preloaded, possible runout issue
                    {
                        for (int j = 0; j < 2; j++)
                        {
                            int canisterNum = 2 * i + j;
                            var state = CanisterState.RunOutError;
                            _canisterSM[canisterNum] = new CanisterStateMachine(canisterNum, GetPreloadSensor, GetHeadSwitch, ref state);
                            ReportInitialState(canisterNum, state);
                            var args = new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventLocalCodes.FILAMENT_RUNOUT,
                            ModelNameFromCanisterNumber(canisterNum), $"Posible filament Runout on Canister {Hse240CanisterIdToTag(canisterNum)}");

                        }

                        failedTools.Add($"T{i}");

                        continue;
                    }
                    if (ToolheadSensors[i] && PreloadSensors[2 * i] && PreloadSensors[2 * i + 1]) // there is filament in head and both canisters are preloaded
                    {

                        BlockTorqueEvent = true;
                        for (int j = 0; j < 2; j++)
                        {

                            CanHandleTorqueError = true;
                            int canisterNum = 2 * i + j;
                            Jog(canisterNum, 100);
                            if (SpinWait.SpinUntil(() => !CanHandleTorqueError, 2000))
                            {
                                Stop(canisterNum);
                                Thread.Sleep(200);
                                var state = CanisterState.Loaded;
                                _canisterSM[canisterNum] = new CanisterStateMachine(canisterNum, GetPreloadSensor, GetHeadSwitch, ref state);
                                ReportInitialState(canisterNum, state);

                                SendCommand(CommandFactory.MoveSteps(canisterNum, -50, 10));
                                if (canisterNum % 2 == 0)
                                {
                                    break;
                                }
                                continue;
                            }
                            else
                            {
                                Stop(canisterNum);
                                Thread.Sleep(200);
                                var state = CanisterState.Preloaded;
                                _canisterSM[canisterNum] = new CanisterStateMachine(canisterNum, GetPreloadSensor, GetHeadSwitch, ref state);
                                ReportInitialState(canisterNum, state);
                            }
                        }
                        CanHandleTorqueError = false;
                        BlockTorqueEvent = false;

                        // Report Initialization Done
                        if (_canisterSM[2 * i].State != CanisterState.Loaded && _canisterSM[2 * i + 1].State != CanisterState.Loaded)
                        {
                            failedTools.Add($"T{i}");
                        }
                    }
                    else
                    {
                        for (int j = 0; j < 2; j++)
                        {
                            int canisterNum = 2 * i + j;
                            if (PreloadSensors[canisterNum] && ToolheadSensors[i])
                            {
                                var state = CanisterState.Loaded;
                                _canisterSM[canisterNum] = new CanisterStateMachine(canisterNum, GetPreloadSensor, GetHeadSwitch, ref state);
                                ReportInitialState(canisterNum, state);
                            }

                        }
                    }
                }

                // Report Initialization Done
                if (failedTools.Count > 0)
                {
                    var failedToolsStr = String.Join(", ", failedTools.ToArray());
                    var msg = $"Not possible to triage the loaded canister on {failedToolsStr}, Please check canisters";
                    var eventFailed = new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventLocalCodes.CANISTER_INITIALIZATION_FAILED,
                                                       ModelNames.SmartFeeder,
                                                       msg);
                    CommonEvents.Processor.AddTask(HseEventArgs.Task(this, eventFailed));
                }
                else
                {

                    var eventSuccess = new HseEventArgs(ErrorSeverity.Information, (uint)EventLocalCodes.CANISTER_INITIALIZATION_DONE,
                                                        ModelNames.SmartFeeder,
                                                        $"Canister initialization completed succesfully");
                    CommonEvents.Processor.AddTask(HseEventArgs.Task(this, eventSuccess));
                }


            }

        }

        private void ReportInitialState(int canisterNum, CanisterState state)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<IntIntArgs>(this, CommonEvents.CanisterStatus, new IntIntArgs() { I = canisterNum, I2 = (int)state }));
            Log?.LogDebug($"Canister {canisterNum} Initialized:{state}");
        }

        /// <summary>
        /// Returns the module description
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "")
        {
            return Preface + " Clear Core Smart Feeder";
        }
        /// <summary>
        /// Connects to Filament Feed
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public bool Connect()
        {
            try
            {

                _clearcore?.Connect();
                timer.Enabled = true;
            }
            catch (Exception ex)
            {
                Log.LogError($"Smart Feeder Connection Error: {ex}");
                return false;
            }
            if (_clearcore?.IsConnected ?? false)
            {
                _UpdateVersion();
                //InitializeCanisters();
                return true;
            }
            return false;
        }

        public void Disconnect()
        {
            timer.Enabled = false;
            _clearcore?.Close();
        }

        /// <summary>
        /// Returns Canister State
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public CanisterState GetState(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            return _canisterSM[canisterNum].State;
        }


        /// <summary>
        /// Commands Load
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <param name="speed">steps/s</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool Load(int canisterNum, int speed)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            DisableAutoMode(canisterNum);

            if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.Load))
            {
                var args = new HseEventArgs(ErrorSeverity.Information, (uint)EventLocalCodes.FILAMENT_LOAD_TIMEOUT,
                                            ModelNameFromCanisterNumber(canisterNum),
                                            $"Canister in wrong state {_canisterSM[canisterNum].State.ToString()}");
                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, args));
                return false;
            }
            TorqueAverageList[canisterNum].Clear();
            SendCommand(CommandFactory.Load(canisterNum, speed));

            return true;
        }

        /// <summary>
        /// Commands Unload
        /// </summary>
        /// <param name="canisterNum">Index starts at 0</param>
        /// <param name="speed">steps/s</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool Unload(int canisterNum, int speed)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            DisableAutoMode(canisterNum);

            if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.Unload))
                return false;

            SendCommand(CommandFactory.Unload(canisterNum, speed));

            return true;
        }


        public bool Stop(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            //if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.Stop))
            //    return false;
            _UpdatePreloadSensor(canisterNum);
            _UpdateHeadSwitch(canisterNum);
            DisableAutoMode(canisterNum);

            SendCommand(new CommandMessage(Command.STOP, canisterNum));

            return true;
        }

        public bool StartAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            var state = _canisterSM[canisterNum].State;
            var isPossible = _canisterSM[canisterNum].IgnoreHeadSwitch;
            var canFireAuto = _canisterSM[canisterNum].CanFire(CanisterTriggers.StartAuto);
            if (!canFireAuto)
                return false;

            _canisterSM[canisterNum].Fire(CanisterTriggers.StartAuto);
            return true;
        }

        public bool StopAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.StopAuto))
                return false;

            _canisterSM[canisterNum].Fire(CanisterTriggers.StopAuto);
            return true;
        }

        /// <summary>
        /// Move filament of canisterNum <paramref name="canisterNum"/> by requested  <paramref name="distance"/> in milimiters
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public bool MoveSteps(int canisterNum, int distance, int speed)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            
            int steps = (int)(distance);
            // Command Steps
            SendCommand(CommandFactory.MoveSteps(canisterNum, steps, speed));
            return true;
        }




        /// <summary>
        /// Returns true if canisterNum is valid
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <param name="speed"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool Jog(int canisterNum, int speed)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            DisableAutoMode(canisterNum);

            if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.Jog))
                return false;

            // Calculate Distance to Steps
            if (speed > 0)
                SendCommand(CommandFactory.JogUp(canisterNum, Math.Abs(speed)));
            else
                SendCommand(CommandFactory.JogDown(canisterNum, Math.Abs(speed)));
            return true;
        }

        public void ResetMotor(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            SendCommand(CommandFactory.ResetMotor(canisterNum));

        }

        /// <summary>
        /// Returns Version of Smart Feeder
        /// </summary>
        /// <returns></returns>
        public Version GetVersion()
        {
            try
            {

                _UpdateVersion();
            }
            catch (Exception ex)
            {
                Log.LogError($"{ex.ToString()}");
                throw;
            }
            return FirmwareVersion;
        }

        /// <summary>
        /// Retruns Preload Sensor State
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool GetPreloadSensor(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            _UpdatePreloadSensor(canisterNum);
            return PreloadSensors[canisterNum];
        }

        public bool GetHeadSwitch(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            _UpdateHeadSwitch(canisterNum);
            return ToolheadSensors[canisterNum / 2];
        }

        /// <summary>
        /// Enables Torque debug on USB communication
        /// </summary>
        public void EnableDebug()
        {
            EnableCommsDebug = true;
            for (int i = 0; i < NumberOfCanisters; ++i)
            {
                SendCommand(CommandFactory.EnableDebug(i));
            }
        }

            #endregion Public

            #region Private


        /// <summary>
        /// Hardware IO mapping to Canister Tag on HSE 240
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private static string Hse240CanisterIdToTag(int id)
        {
            switch (id)
            {
                case 0:
                    return "T0-A";

                case 1:
                    return "T0-B";

                case 2:
                    return "T1-A";

                case 3:
                    return "T1-B";
                default:
                    return "Not Identified";

            }
        }

        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            // Code to be executed at the end of Timer 
            ResetTimer++;
            if (ResetTimer > 2)
            {
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)EventLocalCodes.SMARTFEEDER_CLEARCORE_DISCONNECTED,
                            ModelNames.SmartFeeder,
                            $"ClearCore Disconnected.Please check if the Ethernet cable is connected and Clearcore is Powered on. Try Restarting the HMI");
                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, args));
                Disconnect();

            }

        }

        /// <summary>
        /// Update the TorqueSetPoint using the Torque average measured during load
        /// </summary>
        /// <param name="canisterNum"></param>
        private void UpdateTorqueSetPoint(int canisterNum)
        {
            //Update Torque SetPoint with Average
            if (TorqueAverageList[canisterNum].Count() > 0)
            {
                double torqueAverage = Math.Round(TorqueAverageList[canisterNum].Average(), 2) + TorquePreload;
                TorqueSetPoint[canisterNum] = torqueAverage > 0 ? torqueAverage : TorqueSetPoint[canisterNum];
                CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, CommonEvents.CanisterTorqueSetpoint, new IntDoubleArgs() { I = canisterNum, D = TorqueSetPoint[canisterNum] }));
            }
        }

        /// <summary>
        /// Setter for array property PreloadSensor
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <exception cref="IndexOutOfRangeException"></exception>
        public void SetTorquesValue(int index, double value)
        {
            if (index < 0 || index >= Torques.Length)
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }

            Torques[index] = value;

            CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, CommonEvents.CanisterTorque, new IntDoubleArgs() { I = index, D = value }));
        }

        private void UpdateTorqueAverage(int canisterNum)
        {
            if (TorqueAverageList[canisterNum].Count() > 0)
            {
                double torqueAverage = Math.Round(TorqueAverageList[canisterNum].Average(), 2);
                CommonEvents.Processor.AddTask(new TaskEvent<IntDoubleArgs>(this, CommonEvents.CanisterTorqueAverage, new IntDoubleArgs() { I = canisterNum, D = torqueAverage }));
            }
        }

        private ModelNames ModelNameFromCanisterNumber(int canisterNumber)
        {
            ModelNames Response = ModelNames.NoName;
            switch (canisterNumber)
            {
                case 0:
                    Response = ModelNames.Canister0;
                    break;
                case 1:
                    Response = ModelNames.Canister1;
                    break;
                case 2:
                    Response = ModelNames.Canister2;
                    break;
                case 3:
                    Response = ModelNames.Canister3;
                    break;
            }
            return Response;
        }

        /// <summary>
        /// Request update to firmware version
        /// </summary>
        /// <returns></returns>
        private void _UpdateVersion()
        {
            SendCommand(CommandFactory.Version());

            Thread.Sleep(100);
        }

        /// <summary>
        /// Updates Preload Sensor State
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        private void _UpdatePreloadSensor(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            SendCommand(CommandFactory.GetPreloadSensor(canisterNum));
            Thread.Sleep(100);

        }

        /// <summary>
        /// Returns the value of the head switch
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private void _UpdateHeadSwitch(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!IgnoreHeadSwitch)
            {
                SendCommand(CommandFactory.GetHeadSwitch(canisterNum));
                Thread.Sleep(100);
            }

        }


        /// <summary>
        /// Returns true if valid
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        private bool ValidateCanisterInput(int canisterNum) => canisterNum < NumberOfCanisters && canisterNum >= 0;

        /// <summary>
        /// Returns true if <paramref name="moduleId"/> is valid
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        private bool ValidateModuleId(int moduleId) => ValidateCanisterInput(moduleId) || System.Enum.IsDefined(typeof(ModuleIds), moduleId);

        /// <summary>
        /// Wraps Send method from clearcore device to use <paramref name="command"/>
        /// </summary>
        /// <param name="command"></param>
        private void SendCommand(CommandMessage command)
        {
            if (!ValidateModuleId(command.ModuleId))
                throw new ArgumentOutOfRangeException();
            if (_clearcore.IsConnected)
            {
                _clearcore.Send(command.Message);
            }
            else
                Log.LogError("ClearCore Disconnected, Message not sent: " + command.Message);
        }

        /// <summary>
        /// Check if in auto mode and disable if so
        /// </summary>
        /// <param name="canisterNum"></param>
        private void DisableAutoMode(int canisterNum)
        {
            if (GetState(canisterNum) == CanisterState.AutoMode)
                StopAutoFeed(canisterNum);
        }

        /// <summary>
        /// Returns pulses given the desired <paramref name="millimeters"/>
        /// </summary>
        /// <param name="millimeters"></param>
        /// <returns></returns>
        private int ConvertToPulses(double millimeters) => (int)(millimeters * _stepsPerMilimeter);

        /// <summary>
        /// Setter for array property HeadSensor
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <exception cref="IndexOutOfRangeException"></exception>
        public void SetHeadSensorValue(int index, bool value)
        {
            if (index < 0 || index >=ToolheadSensors.Length)
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }

            ToolheadSensors[index] = value;

            CommonEvents.Processor.AddTask(new TaskEvent<IntBoolArgs>(this, CommonEvents.CanisterHeadStatus, new IntBoolArgs() { I = index, B = value }));

        }

        /// <summary>
        /// Setter for array property PreloadSensor
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <exception cref="IndexOutOfRangeException"></exception>
        public void SetPreloadSensorValue(int index, bool value)
        {
            if (index < 0 || index >= PreloadSensors.Length)
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }

            PreloadSensors[index] = value;

            CommonEvents.Processor.AddTask(new TaskEvent<IntBoolArgs>(this, CommonEvents.CanisterUpperSensor, new IntBoolArgs() { I = index, B  = value }));
        }


        #endregion

        protected virtual void OnTorqueErrorDetected(int canister)
        {
            TorqueErrorDetected?.Invoke(this, canister);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~ClearCoreSmartFeeder()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }


        #endregion Methods

    }



}
