using Common.Events;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hardware.Interfaces;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Data;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Settings;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.SmartFeeder.Interfaces;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Essentium3D.Support.Interfaces;
using Essentium3D.Agito.Domain;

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

        AgitoStatusItem<LoggerState> _loggerState;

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
                //new UdpSocketClient(this, TimeSpan.FromMilliseconds(1000)),
                new BuildVolumeTemperatureClient(this, BuildVolumeBlowerSettings.ControlPeriod),
                new CanisterWatchdogClient(this, TimeSpan.FromSeconds(smartFeederConfig.CanisterOpenAlarmTime)),
            });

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
        

        //TODO: Check if IOboard Client needs to be used to monitor variables
        /// <summary>
        /// Monitor Client for IOBoard device
        /// </summary>
        public class IoBoardClient : MonitorClientBase
        {
            private Hse240 _hse;

            public IoBoardClient(Hse240 hse, TimeSpan interval) : base(interval)
            {
                _hse = hse ?? throw new Exception("Hse object cannot be null");

                Stop = new Action(() => { });
                Callback = StateController;
                Period = interval;
            }

            public void StateController()
            {
                // SD-1369 update status
                //var status = _hse.DataManager.GetHardwareStateMap();
            }
        }



        #endregion IOBoard

        #region Smart Feeder v2
        public int CanisterJogSpeed { get; set; } = 4000; // TODO: Replace with mm/s once the ratio has been stablished
        public ISmartFeeder SmartFeeder { get; set; }


        public class CanisterWatchdogClient : MonitorClientBase
        {
            #region Members

            public event EventHandler<Canister> CanisterOpen;

            private static Support.Enumerations.DigitalState Closed = Support.Enumerations.DigitalState.Low;
            private static Support.Enumerations.DigitalState Open = Support.Enumerations.DigitalState.High;
            private Dictionary<Canister, Support.Enumerations.DigitalState> _canisters;
            private Hse240Base _hse;

            #endregion Members

            #region Constructor

            public CanisterWatchdogClient(Hse240Base hse, TimeSpan interval) : base(interval)
            {
                _canisters = hse.HardwareDevices.All<Canister>().ToDictionary(t => t, t => t.State);
                _hse = hse ?? throw new Exception("Hse object cannot be null");

                Stop = new Action(() => { });
                Callback = StateController;
                Period = interval;
            }

            #endregion Constructor

            #region Methods

            private void StateController()
            {
                try
                {
                    var openCanister = _canisters.FirstOrDefault(t => t.Key.State == Open && t.Value == Open).Key;

                    foreach (var canister in _canisters.Keys)
                    {
                        _canisters[canister] = canister.State;
                    }

                    if (openCanister != null)
                    {
                        OnCanisterOpen(openCanister);
                    }
                }
                catch { }
            }

            private void OnCanisterOpen(Canister canister)
            {
                _hse.RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)HseEvents.CANISTER_OPEN, ModelNames.SmartFeeder, $"Canister {CanisterHseIOToTag(canister.ID)} Open"));

                CanisterOpen?.Invoke(this, canister);
            }

            #endregion Methods
        }

        /// <summary>
        /// Hardware IO mapping to Canister Tag on HSE 240
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private static string CanisterHseIOToTag(int id)
        {
            switch (id)
            {
                case 6:
                    return "T0-A";

                case 5:
                    return "T0-B";

                case 4:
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
                case 6:
                    return 0;

                case 5:
                    return 1;

                case 4:
                    return 2;

                case 3:
                    return 3;
                default:
                    return -1;

            }
        }

        #endregion Smart Feeder v2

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

        /// <summary>
        /// Basic temperature control of the build volume. 
        /// </summary>
        public class BuildVolumeTemperatureClient : MonitorClientBase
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
             *		This controller is created/started during the build process under createStatus() 
             *		and stopped upon disconnect() or stopRefreshData().
             *		
             */
            #endregion Description

            #region Members

            private ControlState _state = ControlState.Unknown;
            private Stopwatch _sw = new Stopwatch();
            private bool _unhandledState;
            private Hse240 _hse;

            #endregion Members

            #region Constructor

            public BuildVolumeTemperatureClient(Hse240 hse, TimeSpan period) : base(period)
            {
                _hse = hse ?? throw new Exception("Settings cannot be null");
                _state = ControlState.Off;

                Callback = StateController;
                Stop = Stopped;
            }

            #endregion Constructor

            #region Methods

            protected void Stopped()
            {
                _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                _state = ControlState.Unknown;
                _sw.Reset();
            }

            private void StateController()
            {
                try
                {
                    var settings = _hse.BuildVolumeBlowerSettings;

                    if (_state != ControlState.Idle)
                    {
                        if (settings.DisableTemperatureMonitoring)
                        {
                            _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                            _state = ControlState.Idle;
                            _sw.Restart();
                        }
                    }

                    switch (_state)
                    {
                        case ControlState.Idle:
                            {
                                if (!settings.DisableTemperatureMonitoring)
                                {
                                    _state = ControlState.Off;
                                }

                                break;
                            }
                        case ControlState.Off:
                            {
                                var temperature = _hse.GetBuildVolumeMaxTemperature();

                                if (temperature > settings.AutoOnTemperature)
                                {
                                    var speed = Math.Max(settings.AutoOnSpeed, settings.OverrideSpeed);

                                    _hse.SetAllBuildVolumeBlowerFans(speed);
                                    _state = ControlState.On;
                                    _sw.Restart();
                                }

                                break;
                            }
                        case ControlState.On:
                            {
                                if (_sw.Elapsed.TotalMinutes > settings.AutoOnTimeMinutes)
                                {
                                    _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                                    _state = ControlState.Off;
                                    _sw.Reset();
                                }

                                break;
                            }
                        default:
                            {
                                Console.WriteLine($"Encountered an unhandled state {_state} in {nameof(BuildVolumeTemperatureClient)}.");

                                break;
                            }
                    }

                    Period = _hse.BuildVolumeBlowerSettings.ControlPeriod;
                }
                catch (Exception ex) { }
            }

            #endregion Methods

            #region Nested

            private enum ControlState
            {
                Unknown,
                Idle,
                On,
                Off,
            }

            #endregion Nested
        }

        #endregion Build Volume



    }

}