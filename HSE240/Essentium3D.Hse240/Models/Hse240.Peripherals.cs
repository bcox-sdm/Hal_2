using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hardware.Interfaces;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Data;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Settings;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.SmartFeeder.Interfaces;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Timers;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240
    {
        #region Description
        /*
         *	Description:
         *		Contains all peripheral definitions and controls
         *	
         *	Application:
         *		HSE 240
         *		
         *	Developer:
         *		Essentium Controls Team
         *		
         */
        #endregion Description

        #region Members

        /// <summary>
        /// Manage peripheral monitors
        /// </summary>
        private PeripheralsMonitor _peripheralsMonitor;

        /// <summary>
        /// Swap Axis model
        /// </summary>
        protected ISwapAxis SwapAxis { get; set; }

        AgitoStatusItem<LoggerState> _loggerState;

        BackgroundWorker dryerWorker;
        private int _dryerFanOnTime;
        private bool _dryerRestartCountdown = false;
        private readonly object _dryerLockObject = new object();

        private System.Timers.Timer[] _canisterOpenTimers;
        private const eDigitalState CanisterClosed = eDigitalState.True;
        private const eDigitalState CanisterOpen = eDigitalState.False;

        #endregion Members

        public bool DataLoggerState
        {
            get
            {
                if (_loggerState == null)
                    return false;
                switch (_loggerState.Value)
                {
                    case LoggerState.LOGGING:
                        return true;
                    case LoggerState.NOT_LOGGING:
                    case LoggerState.TEMPORARY_PAUSED:
                    default:
                        return false;
                }
            }
        }

        /// <summary>
        /// Builds HSE 240 Peripherals
        /// </summary>
        public override void CreatePeripherals()
        {
            SafetyDoorSettings = SafetyDoorSettings.Load($"{_featuresPath}{FileNames.SAFETY_DOOR_PARAMS}").Save();
            //Configure Calibration Sensor
            var calSensorConfig = CalibrationSensorSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_SENSOR_CONFIG}").Save();

            var calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new AgitoDigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            var softEnablePort = Controller101Axes.First(a => a.PortIdChar == SoftEnableSettings.SoftEnablePort);
            SoftEnable = new AgitoDigitalOutput(softEnablePort, SoftEnableSettings.SoftEnableOutput);

            var smartFeederConfig = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}").Save();
            SmartFeeder = new ClearCoreSmartFeeder(smartFeederConfig.IpAddress, smartFeederConfig.port, smartFeederConfig.NumberOfCanisters, smartFeederConfig.DisableHeadSwitches)
            {
                AntiWindupThreashold = smartFeederConfig.AntiWindupThreashold,
                FeedSpeed = smartFeederConfig.FeedSpeed,
                Ki = smartFeederConfig.Ki,
                MaxIntegral = smartFeederConfig.MaxIntegral,
                TorqueSetPoint = smartFeederConfig.TorqueSetPoint,
                PulsesPerMM_Denominator = smartFeederConfig.PulsesPerMM_Denominator,
                PulsesPerMM_Numerator = smartFeederConfig.PulsesPerMM_Numerator,
                TorqueThreshold = smartFeederConfig.TorqueThreshold,
                TorquePreload = smartFeederConfig.TorquePreload
            };

            // Configure vacuum bed pressure sensor
            VacuumBedPWMSettings = VacuumBedPWMSettings.Load($"{_featuresPath}{FileNames.VACUUM_BED_PARAMS}").Save();
            PressureSensor = new AnalogInput(X0, 1);

            // This peripheal is using MonitorClientBase architecture
            // This is useful to create monitors for different devices with different monitoring rates
            _peripheralsMonitor = new PeripheralsMonitor(new List<IMonitorClient>()
            {
                new BuildVolumeTemperatureClient(this, BuildVolumeBlowerSettings.ControlPeriod),
                });


            // Subscribe to canister event and check for open canister event and start a timer, if canister close then close the timer
            // Subscribe to canister event and check for close canister and call dryerHandler, and cancel the timer for open canister
            _canisterOpenTimers = new System.Timers.Timer[smartFeederConfig.NumberOfCanisters];
            // Initialize timers for each canister
            for (int i = 0; i < _canisterOpenTimers.Length; i++)
            {
                _canisterOpenTimers[i] = new System.Timers.Timer(smartFeederConfig.CanisterOpenAlarmTime*1000); // Set the interval to 10 seconds
                var localIndex = i;
                _canisterOpenTimers[i].Elapsed += (sender, e) => OnCanisterOpenTimerElapsed(sender, e, localIndex);
                _canisterOpenTimers[i].AutoReset = false; // So it only ticks once
            }

            // It will be convenient to change the canister event to IntDigitalStateArg
            GatedEventBase.Subscribe(CommonEvents.Canister5Closed, Canister5CloseHandler);
            GatedEventBase.Subscribe(CommonEvents.Canister4Closed, Canister4CloseHandler);
            GatedEventBase.Subscribe(CommonEvents.Canister3Closed, Canister3CloseHandler);
            GatedEventBase.Subscribe(CommonEvents.Canister2Closed, Canister2CloseHandler);

            // Initialize dryer worker
            _dryerFanOnTime = smartFeederConfig.DryerFanOnTime;
            dryerWorker = new BackgroundWorker();
            dryerWorker.DoWork += DryerWorker_DoWork;
            dryerWorker.RunWorkerCompleted += DryerWorker_RunWorkerCompleted;

        }

        /// <summary>
        /// Creates monitoring for peripherals
        /// </summary>
        protected override void CreatePeripheralStatus()
        {
            _loggerState = new AgitoStatusItem<LoggerState>(Messenger101, "ALoggerStatus[3]", x => (LoggerState)x);
            _statusMonitor.agitoStatusItems.Add(_loggerState);

            CalibrationSensorStatus = new AgitoStatusItem<bool>((CalibrationSensor as AgitoDigitalInput).IOSource, "DInPort", x => (x & 1 << (CalibrationSensor as AgitoDigitalInput).InputNum - 1) != 0);
            _statusMonitor.agitoStatusItems.Add(CalibrationSensorStatus);

            // List of Mcode with the same conversion. 
            foreach (var mCode in PeripheralMCode)
            {
                foreach (var requestSetParams in PeripheralMCode[mCode.Key].RequestSetParameterList)
                {
                    // Add request monitor for each request setpoint param group in this mcode
                    Register requestRegisterSarg = requestSetParams.RequestRegister;
                    requestSetParams.RequestMonitor = new AgitoStatusItem<bool>(Messenger101, requestRegisterSarg.ToString(), x => x != 0);
                    _statusMonitor.agitoStatusItems.Add(requestSetParams.RequestMonitor);

                    // Add setpoint monitor for each request setpoint param group in this mcode
                    Register setpointtRegisterSarg = requestSetParams.SetpointRegister;
                    requestSetParams.SetpointMonitor = new AgitoStatusItem<double>(Messenger101, setpointtRegisterSarg.ToString(), x => x);
                    _statusMonitor.agitoStatusItems.Add(requestSetParams.SetpointMonitor);
                }
            }
        }

        #region Interface Boards / PWM Board


        public SerialFanDevice InterfaceBoard => SerialPwmDeviceV1.Instance;

        public bool InterfaceConnected
        {
            get
            {
                if (Hardware.Data.DataManager.Instance is not null)
                    return Hardware.Data.DataManager.Instance.IsPwmBoardConnected();
                return false;
            }
        }

        public bool InitializePwmBoard()
        {
            /*
                Please default the BV Blower PWM Frequency to 8KHz
                Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
                For Part Blower Fans, please default the frequency to 4KHz
                For BV Light, please default the PWM frequency to 10KHz, and Duty to 50%
                For Heat Break Fans, it doesn't matter as it is just ON/OFF control
                Interface Board (HSE 240)

                Fan 1 (Head 0 (T0) Heat Break Fan) 100%/10000
                Fan 2 (Head 0 (T0) Part Blower Fan) 100%/4000

                Fan 3 (Head 1 (T1) Heat Break Fan) 100%/10000
                Fan 3 (Head 1 (T1) Part Blower Fan) 100%/4000

                Fan 7 (Left BV DC Blower Fan) 50%/8000
                Fan 8 (Right BV DC Blower Fan) 50%/8000

                Lght 1 (Left side BV Light) 50%/10000
                Lght 2 (Right side BV Light) 50%/10000
            */

            var connected = Hardware.Data.DataManager.Instance.ConnectPwmBoard();

            if (connected)
            {
                HardwareDevices.All<IPwmBlower>().Select(t => (t as PwmIoDeviceBase).Initialize(8000, 0, false)).ToList();
                HardwareDevices.All<IPwmLight>().Select(t => (t as PwmIoDeviceBase).Initialize(10000, 50, true)).ToList();
                HardwareDevices.All<IPwmFan>().Select(t => (t as PwmIoDeviceBase).Initialize(4000, 100, false)).ToList();

                if (connected)
                {
                    int mayor = InterfaceBoard?.GetFirmwareRevisionInfo() ?? 0;
                    var version = new Version($"{mayor}.0.0");
                    if (Versions.InterfaceBoard > version)
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR, ModelNames.InterfaceBoard,
                                                       $"Expected Version: {Versions.InterfaceBoard}\n Interface Board Version: {version}"));
                }

            }
            return connected;
        }

        // Controls the heatbreak Fan on every status update
        public void ControlHeatbreakFan(double h0Temp, double h1Temp)
        {
            var fan1 = HardwareDevices.Single<PwmFan1>();
            var fan3 = HardwareDevices.Single<PwmFan3>();

            if (h0Temp > 40.0)
            {
                fan1.Enable = true;
                fan1.DutyCycle = 100;
            }
            else
            {
                fan1.Enable = false;
                fan1.DutyCycle = 0;
            }

            if (h1Temp > 40.0)
            {
                fan3.Enable = true;
                fan3.DutyCycle = 100;
            }
            else
            {
                fan3.Enable = false;
                fan3.DutyCycle = 0;
            }


        }

        #endregion Interface Boards / PWM Board

        #region IOBoard

        /// <summary>
        /// Returns true if IOBoard is connected
        /// </summary>
        public bool IOBoardConnected {
            get
            {
                if(Hardware.Data.DataManager.Instance is not null)
                   return DataManager.Instance.IoBoard.IsConnected();
                return false;
            }
        }

        private bool InitializeIOBoard()
        {
            bool connected = Hardware.Data.DataManager.Instance.ConnectIoBoard();
            if (connected)
            {
                var version = new Version(DataManager.Instance.IoBoard.GetVersion());
                if (Versions.IOBoard > version)
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR, ModelNames.Ioboard,
                                                   $"Expected Version: {Versions.IOBoard}\n IOboard Version: {version}"));

                CanisterClosedHandler();
            }
            return connected;
        }

        private void DisconnectIOBoard()
        {
            Hardware.Data.DataManager.Instance.DisconnectIoBoard();
        }

        /// <summary>
        /// Returns the status of IOBoard heaters
        /// </summary>
        public IOBoardStatus IOBoardHeaterStatus
        {
            get
            {
                var status = new IOBoardStatus();
                var isConnected = IoBoardV1.Instance.IsConnected();
                status.BedInTemperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.InnerBed) : 110;
                status.BedOutTemperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.OuterBed) : 120;
                status.IR1Temperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR1) : 130;
                status.IR2Temperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR2) : 140;
                return status;

            }
        }

        /// <summary>
        /// Get all safety devices 
        /// </summary>
        public SafetyStatus SafetyStatus => IoBoardV1.Instance.GetSafetyFlags();
        

        #endregion IOBoard

        #region Dryer   

        /// <summary>
        /// Enables or disables the dryer
        /// </summary>
        /// <param name="state"></param>
        private void TurnOnOffDryer1(bool state)
        {
            var dryer = HardwareDevices.Single<Dryer1>();
            dryer.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        /// <summary>
        /// Enable or disable the fans on the canister to activate the drying
        /// </summary>
        /// <param name="state"></param>
        internal void TurnOnOffDryer2(bool state)
        {
            var dryer = HardwareDevices.Single<Dryer2>();
            dryer.SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        /// <summary>
        /// After time elapsed call dryer worker complete to shutdown dryer fan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DryerWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            TurnOnOffDryer2(true);
            int counter = _dryerFanOnTime;
            while (counter > 0)
            {
                Thread.Sleep(1000); // Wait for 1 second
                counter--;

                lock (_dryerLockObject)
                {
                    if (_dryerRestartCountdown)
                    {
                        counter = _dryerFanOnTime;
                        _dryerRestartCountdown = false;
                    }
                }
            }
        }

        /// <summary>
        /// After time elapsed call dryer worker complete to shutdown dryer fan
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DryerWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            TurnOnOffDryer2(false);
        }

        /// <summary>
        /// handles the close event by starting or restarting the dryer worker
        /// </summary>
        private void CanisterClosedHandler()
        {
            lock (_dryerLockObject)
            {
                if (!dryerWorker.IsBusy)
                {
                    dryerWorker.RunWorkerAsync();
                }
                else
                {
                    // Restart the countdown
                    _dryerRestartCountdown = true;
                }
            }
        }


        #endregion Dryer

        #region Smart Feeder v2
        public int CanisterJogSpeed { get; set; } = 4000; // TODO: Replace with mm/s once the ratio has been stablished
        public ISmartFeeder SmartFeeder { get; set; }
        private bool InitializeSmartFeeder()
        {
            Ping myPing = new Ping();
            PingReply reply = myPing.Send(SmartFeeder.IpAddress);
            if (reply != null && reply.Status == IPStatus.Success)
            {
                Logger.WriteDebug("Smart Feeder Server found attempting to connect...");
            }
            else
            {
                Logger.WriteDebug("Attempting to run smart feeder without connection using server simulator");
                SmartFeeder = new ClearCoreSmartFeeder("127.0.0.1",
                                                       SmartFeeder.Port,
                                                       SmartFeeder.NumberOfCanisters,
                                                       SmartFeeder.IgnoreHeadSwitch);

            }
            try
            {
                SmartFeeder.Connect();
                Logger.WriteDebug($"Smart Feeder connected to {SmartFeeder.IpAddress}:{SmartFeeder.Port}");
                if (SmartFeeder.IpAddress.ToString() != "127.0.0.1")
                {
                    var version = SmartFeeder.GetVersion();
                    if (Versions.SmartFeeder > version)
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR, ModelNames.SmartFeeder,
                                                       $"Expected Version: {Versions.SmartFeeder}\n Smart Feeder Version: {version}"));
                }
                return true;
            }
            catch (Exception)
            {
                Logger.WriteError($"Not possible to connect to Smart Feeder {SmartFeeder.IpAddress}:{SmartFeeder.Port}");
                return false;
            }
        }

        #endregion Smart Feeder v2

        #region Canisters


        /// <summary>
        /// Hardware IO mapping to Canister Tag on HSE 240
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private static string CanisterIdToTag(int id)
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

        /// <summary>
        /// Hardware IO mapping to CAnister Id on HSE 240
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private static int CanisterIOidToCanisterId(int id)
        {
            switch (id)
            {
                case 5:
                    return 0;

                case 4:
                    return 1;

                case 3:
                    return 2;

                case 2:
                    return 3;
                default:
                    return -1;

            }
        }



        private void Canister5CloseHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (args.State == CanisterClosed)
            {
                CanisterClosedHandler();
                StopOpenCanisterTimer(CanisterIOidToCanisterId(5));
            }
            if (args.State == CanisterOpen)
            {
                StartOpenCanisterTimer(CanisterIOidToCanisterId(5));
            }
        }

        private void Canister4CloseHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (args.State == CanisterClosed)
            {
                CanisterClosedHandler();
                StopOpenCanisterTimer(CanisterIOidToCanisterId(4));
            }
            if (args.State == CanisterOpen)
            {
                StartOpenCanisterTimer(CanisterIOidToCanisterId(4));
            }
        }

        private void Canister3CloseHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (args.State == CanisterClosed)
            {
                CanisterClosedHandler();
                StopOpenCanisterTimer(CanisterIOidToCanisterId(3));
            }
            if (args.State == eDigitalState.True)
            {
                StartOpenCanisterTimer(CanisterIOidToCanisterId(3));
            }
        }

        private void Canister2CloseHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (args.State == CanisterClosed)
            {
                CanisterClosedHandler();
                StopOpenCanisterTimer(CanisterIOidToCanisterId(2));
            }
            if (args.State == eDigitalState.True)
            {
                StartOpenCanisterTimer(CanisterIOidToCanisterId(2));
            }
        }

        public void StartOpenCanisterTimer(int canisterId)
        {
            // Start the timer for the specified canister
            if (canisterId >= 0 && canisterId < _canisterOpenTimers.Length)
            {
                _canisterOpenTimers[canisterId].Start();
            }
        }

        public void StopOpenCanisterTimer(int canisterId)
        {
            // Stop the timer for the specified canister
            if (canisterId >= 0 && canisterId < _canisterOpenTimers.Length)
            {
                _canisterOpenTimers[canisterId].Stop();
            }
        }

        private void OnCanisterOpenTimerElapsed(object sender, ElapsedEventArgs e, int canisterId)
        {
            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)HseEvents.CANISTER_OPEN, ModelNames.SmartFeeder, $"Canister {CanisterIdToTag(canisterId)} Open"));
        }

        #endregion Canisters

        #region Software Enable

        public SoftEnableSettings SoftEnableSettings { get; internal set; }
        #endregion Software Enable

        #region Safety Door

        public SafetyDoorSettings SafetyDoorSettings { get; internal set; }

        /// <summary>
        /// Open Safety Door
        /// </summary>
        public void OpenDoor()
        {
            if(SafetyDoorSettings.OpenIsHigh)
                IoBoardV1.Instance.SetDoorPinState(DoorState.HIGH);
            else
                IoBoardV1.Instance.SetDoorPinState(DoorState.LOW);
        }

        /// <summary>
        /// Close Safety Door
        /// </summary>
        public void CloseDoor()
        {
            if (SafetyDoorSettings.OpenIsHigh)
                IoBoardV1.Instance.SetDoorPinState(DoorState.LOW);
            else
                IoBoardV1.Instance.SetDoorPinState(DoorState.HIGH);
        }

        #endregion Safety Door

        #region VacuumBed

        public VacuumBedPWMSettings VacuumBedPWMSettings { get; internal set; }

        PwmFan5 _vacuumBed => HardwareDevices.Single<PwmFan5>();
        public void VacuumBedSetDutyCycle(double dutyCycle)
        {
            if (!InterfaceBoard.IsConnected())
                return;

            _vacuumBed.DutyCycle = dutyCycle;
        }
        public double VacuumBedGetDutyCycle() => _vacuumBed.DutyCycle;
        public void VacuumBedSetEnable(bool enable)
        {

            if (!InterfaceBoard.IsConnected())
                return;

            _vacuumBed.Enable = enable;
        }
        public bool VacuumBedGetEnable() => _vacuumBed.Enable;

        #endregion VacuumBed

        #region Heated Bed
        public void SetBedTemperature(double temperature)
        {
            var heater = HardwareDevices.Single<InnerBedHeater>();

            if (temperature < 10)
            {
                heater.Enable = false;
            }
            else
            {
                heater.Enable = true;
            }

            heater.Setpoint = temperature;
        }

        #endregion Heated Bed

        #region Build Volume

        public BuildVolumeHeaterSettings BuildVolumeHeaterSettings { get; set; }

        /// <summary>
        /// Sets temperature for Build Volume Chamber
        /// </summary>
        /// <param name="temperature"></param>
        public void SetChamberTemperature(double temperature)
        {
            var heater1 = HardwareDevices.Single<OuterBedHeater>();
            var heater2 = HardwareDevices.Single<InfraredHeater1>();
            var heater3 = HardwareDevices.Single<InfraredHeater2>();
            var blowerSpeed = BuildVolumeBlowerSettings.AutoOnSpeed;
            var buildVolumeTempManual = (int)temperature * BuildVolumeHeaterSettings.BuildVolumeTempScaler;

            if (temperature < 10)
            {
                heater1.Enable = false;
                heater2.Enable = false;
                heater3.Enable = false;

                heater1.Setpoint = buildVolumeTempManual;
                heater2.Setpoint = buildVolumeTempManual;
                heater3.Setpoint = buildVolumeTempManual;
            }
            else
            {
                heater1.Enable = true;
                heater2.Enable = true;
                heater3.Enable = true;

                int offset_H1 = BuildVolumeHeaterSettings.BuildVolumeH1Offset;
                int offset_H2 = BuildVolumeHeaterSettings.BuildVolumeH2Offset;
                int offset_H3 = BuildVolumeHeaterSettings.BuildVolumeH3Offset;

                heater1.Setpoint = buildVolumeTempManual + offset_H1;
                heater2.Setpoint = buildVolumeTempManual + offset_H2;
                heater3.Setpoint = buildVolumeTempManual + offset_H3;
            }
            SetAllBuildVolumeBlowerFans(blowerSpeed);
        }

        /// <summary>
        /// Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
        /// </summary>
        public void SetAllBuildVolumeBlowerFans(double dutyCycle)
        {
            var maxSpeed = BuildVolumeBlowerSettings.MaxSpeed;
            var minSpeed = 0;

            if (!InterfaceBoard.IsConnected())
                return;

            foreach (var device in HardwareDevices.All<IPwmBlower>())
            {
                device.Enable = true;
                device.DutyCycle = dutyCycle.Clamp(minSpeed, maxSpeed);
            }
        }

        public void SetBuildVolumeLights(bool lightsChecked)
        {
            foreach (var device in HardwareDevices.All<IPwmLight>())
            {
                device.Enable = lightsChecked;
            }

            Logger.WriteInfo($"Build Volume Lights {(lightsChecked ? "Enabled" : "Disabled")}");
        }

        #endregion Build Volume



    }

}