using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hardware.Enums.Teknik;
using Essentium3D.Hardware.Models;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Interfaces;
using log4net;
using System.Net;
using System.Threading;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using NLog;

namespace Essentium3D.SmartFeeder.Models
{
    public class ClearCoreSmartFeeder : ISmartFeeder
    {
        #region private members

        ClearCoreClient _clearcore;
        string clearCoreMessage;
        List<CanisterStateMachine> _canisterSM = new List<CanisterStateMachine>();


        double _stepsPerMilimeter => PulsesPerMM_Numerator / PulsesPerMM_Denominator; //steps for 1 milimeter

        double[] _smallpulsesSyncMode; //Pulses accumulator
        double[] _integralValue; //Pulses accumulator
        DateTime[] _lastTime; //Time tracker for Ki calculation 

        private enum ErrorCodes
        {
            FILAMENT_RUNOUT = (1 << 21),
            FILAMENT_LOAD_TIMEOUT = (1 << 22),
            FILAMENT_UNLOAD_TIMEOUT = (1 << 23),
            THERMAL_RUNAWAY = (1 << 24),
            SMARTFEEDER_TORQUE_ERROR = (1 << 25),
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
        public double Ki { get; set; } = 0.2;
        public double AntiWindupThreashold { get; set; } = 1.0;
        public double TorqueSetPoint { get; set; } = 2.0;
        public double MaxIntegral = 100;

        public virtual Version FirmwareVersion { get; set; } = new Version("0.0.0");

        public virtual int[] Torques { get; set; }
        public virtual int[] MotorStatus { get; set; }

        // public virtual CanisterState[] CanisterStates { get; set; }

        public virtual bool[] PreloadSensors { get; set; }

        public virtual bool[] ToolheadSensors { get; set; }

        //TODO:  Remove from IDescribe 
        public ILog log => CommonEvents.log;

        public int TorqueThreshold { get; set; } = 8; // In percentage of max torque

        internal static Microsoft.Extensions.Logging.ILogger Log = null;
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
            if(Log is null)
            {
                // Create an instance of Microsoft.Extension.Logging.ILoggerFactory
                var loggerFactory = LoggerFactory.Create(builder =>
                {
                    builder.AddNLog();  // Add NLog to the logging pipeline
                });

                NLog.LogManager.Setup().LoadConfiguration(builder => {
                    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info).WriteToConsole();
                    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Debug).WriteToFile(fileName: "SmartFeederLogger.txt");
                    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Trace).WriteToFile(fileName: "SmartFeederLogTrace.txt");
                });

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
            Torques = new int[NumberOfCanisters];
            MotorStatus = new int[NumberOfCanisters];
            PreloadSensors = new bool[NumberOfCanisters];
            ToolheadSensors = new bool[2];
            _smallpulsesSyncMode = new double[NumberOfCanisters];
            _integralValue = new double[NumberOfCanisters];
            _lastTime = new DateTime[NumberOfCanisters];

            // Subscribe to eventHandler
            if (AppEvents.ExtruderPosition != null)
            {
                AppEvents.ExtruderPosition.Event += ExtruderPositionHandler;
                Log.LogInformation("SmartFeeder AppEvents.ExtruderPosition subscription successful");
            }
            else
            {
                Log.LogDebug("AppEvents.ExtruderPosition is null");
            }

            _canisterSM = new List<CanisterStateMachine>();
            for (int i = 0; i < NumberOfCanisters; i++)
            {
                var state = PreloadSensors[i] ? CanisterState.Preloaded : CanisterState.Empty;
                _canisterSM.Add( new CanisterStateMachine(i, GetPreloadSensor, GetHeadSwitch, ref state));
                _canisterSM.Last().IgnoreHeadSwitch = IgnoreHeadSwitch;
            }

        }

        #endregion Constructors

        private void InitializeCanistersSM()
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

        }


        #region EventHandlers

        Queue<string> _receivedMessages = new Queue<string>();

        private void DataReceived(object? sender, string dataRead)
        {
            // Create new thread for every event
            // https://www.codeproject.com/Articles/5341837/Asynchronous-Events-in-Csharp
            Task.Factory.StartNew(
            () =>
            {
                try
                {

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
                                Torques[responseMsg.ModuleId] = responseMsg.Parameters[0];
                                if (Math.Abs(Torques[responseMsg.ModuleId]) >= TorqueThreshold)
                                {
                                    OnTorqueErrorDetected(responseMsg.ModuleId);
                                    Stop(responseMsg.ModuleId);
                                    HseEventArgs torqueErrorInfo = new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.SMARTFEEDER_TORQUE_ERROR, 
                                                                                    $"CANISTER_{responseMsg.ModuleId}", 
                                                                                    $"Canister {responseMsg.ModuleId} torque has exceeded threshold {TorqueThreshold}%");
                                    CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HseEvent, torqueErrorInfo));
                                }
                                break;
                            case Response.STATUS:
                                for (int i = 0; i < NumberOfCanisters; i++)
                                {
                                    MotorStatus[i] = responseMsg.Parameters[i];
                                }
                                break;
                            case Response.PRELOADED:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.Preload))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Preload);
                                }
                                PreloadSensors[responseMsg.ModuleId] = true;
                                break;
                            case Response.HEADSWITCH_PRESSED:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.LoadDone))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.LoadDone);
                                    Stop(responseMsg.ModuleId);
                                }
                                ToolheadSensors[responseMsg.ModuleId / 2] = true;
                                
                                Log.LogInformation($"HeadSwitch Pressed: {responseMsg.ModuleId}");
                                break;
                            case Response.RUNOUT:
                                var args = new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.FILAMENT_RUNOUT, 
                                                            $"CANISTER_{responseMsg.ModuleId}", 
                                                            $"Filament Runout on Canister {responseMsg.ModuleId}");
                                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.HseEvent, args));
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Runout);
                                PreloadSensors[responseMsg.ModuleId] = false;
                                break;
                            case Response.LOADING:
                                _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Load);
                                break;
                            case Response.LOAD_DONE:
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.LoadDone))  //Check if is unloading
                                {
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
                                if (_canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.UnloadDone))  //Check if is unloading
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.UnloadDone);

                                    Task.Run(() =>
                                    {
                                        Task.Delay(1000).Wait();
                                        Stop(responseMsg.ModuleId);
                                    });

                                }
                                PreloadSensors[responseMsg.ModuleId] = false;
                                break;
                            case Response.INVALID_UNLOAD:
                                Log.LogError($"Invalid Unload command to canister: {responseMsg.ModuleId}");
                                break;
                            case Response.INVALID_MOVE_STEPS:
                                Log.LogError($"Invalid Move Steps command to canister: {responseMsg.ModuleId}");
                                break;
                            case Response.STOPPED:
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
                                PreloadSensors[responseMsg.ModuleId] = responseMsg.Parameters[0] > 0;
                                var state = _canisterSM[responseMsg.ModuleId].State;
                                if (PreloadSensors[responseMsg.ModuleId] && _canisterSM[responseMsg.ModuleId].CanFire(CanisterTriggers.Preload))
                                {
                                    _canisterSM[responseMsg.ModuleId].Fire(CanisterTriggers.Preload);
                                }
                                break;
                            case Response.HEADSWITCH:
                                ToolheadSensors[responseMsg.ModuleId / 2] = responseMsg.Parameters[0] != 0;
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
            }
            catch (Exception ex)
            {
                Log.LogError($"Smart Feeder Connection Error: {ex}");
                return false;
            }
            if (_clearcore?.IsConnected ?? false)
            {
                _UpdateVersion();
                InitializeCanistersSM();
                return true;
            }
            return false;
        }

        public void Disconnect()
        {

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
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool Load(int canisterNum, int speed)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            DisableAutoMode(canisterNum);

            if (!_canisterSM[canisterNum].CanFire(CanisterTriggers.Load))
                return false;

            SendCommand(CommandFactory.Load(canisterNum, speed));

            return true;
        }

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
            ;
            if (_canisterSM[canisterNum].State != CanisterState.AutoMode)
            {
                Log.LogError($"Canister {canisterNum} is not in Auto Feed Mode");
                return false;
            }


            // Calculate Distance to Steps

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

        #endregion Public

        #region Private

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
        private bool ValidateModuleId(int moduleId) => ValidateCanisterInput(moduleId) || Enum.IsDefined(typeof(ModuleIds), moduleId);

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


        private double[] _previousPosition = new double[2];
        private void ExtruderPositionHandler(IDescribe sender, GatedEventBase thisEvent, IntDoubleArgs args)
        {
            int feedrate = ConvertToPulses(FeedSpeed);
            var newPosition = args.D;
            switch (args.I)
            {
                case 0:
                    double EDiff = newPosition - _previousPosition[0];
                    FeedTorqueControl(0, EDiff);
                    FeedTorqueControl(1, EDiff);
                    _previousPosition[0] = args.D;
                    break;
                case 1:
                    EDiff = -(newPosition - _previousPosition[1]);
                    if (Math.Abs(EDiff) < 0.1)   // Ignore small movements and wait for larger differences
                        return;
                    FeedTorqueControl(2, EDiff);
                    FeedTorqueControl(3, EDiff);
                    _previousPosition[1] = args.D;
                    break;
                default:
                    break;
            }
        }

        private double[] integralSteps = new double[4];


        public void ResetIntegral(int canisterNum)
        {
            integralSteps[canisterNum] = 0;
        }
        /// <summary>
        /// Calculates the pulses needed to maintain filament with no tension or compression
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <param name="positionDifference"></param>
        private void FeedTorqueControl(int canisterNum, double positionDifference)
        {
            if (_canisterSM[canisterNum].State == CanisterState.AutoMode)
            {
                var feedrate = ConvertToPulses(FeedSpeed);

                // Check there is motion
                // WHY 200?? what happens if is a short motion
                MotorReadyState motorStatus = (MotorReadyState)MotorStatus[canisterNum];
                if (Math.Abs(positionDifference) > 200.0 || motorStatus.HasFlag(MotorReadyState.MOTOR_FAULTED))
                {
                    return;
                }
                else
                {
                    // Torque Compensation
                    double torqueError = TorqueSetPoint - Torques[canisterNum];

                    double dt = (DateTime.Now - _lastTime[canisterNum]).TotalSeconds;
                    dt = Math.Max(0.0001, dt); // Avoid division by zero
                    if (Math.Abs(torqueError) > AntiWindupThreashold)
                    {
                        _integralValue[canisterNum] += Ki * torqueError * dt ;
                        _integralValue[canisterNum] = Math.Max(-MaxIntegral, Math.Min(MaxIntegral, _integralValue[canisterNum]));
                    }
                    else
                        _integralValue[canisterNum] = 0;
                    
                    _lastTime[canisterNum] = DateTime.Now;


                    double multiplier = _stepsPerMilimeter ;
                    double pulses = (double)positionDifference * multiplier + _integralValue[canisterNum];
                    // WHY 1000 and why ignore more than that??
                    if (Math.Abs(pulses) < 1000)
                    {
                        // Control needs more than 2 pulses to work, accumulate small ones until exceds the minimum required
                        if (Math.Abs(pulses) <= 2.0)
                        {
                            _smallpulsesSyncMode[canisterNum] += pulses;
                            // Check if minimum and send accumulated value
                            if (_smallpulsesSyncMode[canisterNum] >= 2)
                            {
                                pulses = _smallpulsesSyncMode[canisterNum];
                                _smallpulsesSyncMode[canisterNum] = 0.0; // reset accumulator
                                MoveSteps(canisterNum, (int)pulses, feedrate);
                            }
                        }
                        else
                        {
                            MoveSteps(canisterNum, (int)pulses, feedrate);
                            
                        }

                        Log.LogTrace($"{(int)pulses},{positionDifference:0.00},{_integralValue[canisterNum]:0.00},{torqueError:0.0}");

                    }
                    else
                    {
                        Log.LogError("Smart Feeder Step Error: " + pulses);
                    }
                }


            }
        }

        /// <summary>
        /// Returns pulses given the desired <paramref name="millimeters"/>
        /// </summary>
        /// <param name="millimeters"></param>
        /// <returns></returns>
        private int ConvertToPulses(double millimeters) => (int)(millimeters * _stepsPerMilimeter);


        #endregion

        protected virtual void OnTorqueErrorDetected(int canister)
        {
            TorqueErrorDetected?.Invoke(this, canister);
        }


        #endregion Methods

    }



}
