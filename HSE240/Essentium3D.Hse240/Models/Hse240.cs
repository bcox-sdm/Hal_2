using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.Hardware.Models;
using Essentium3D.Hardware.Interfaces;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hse240.Data;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Models;
using Essentium3D.Support.Interfaces;
using MathNet.Numerics.LinearAlgebra.Double;
using Model_gRPC_Event_Bridge;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.SmartFeeder.Models;
using System.Net.NetworkInformation;
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Interfaces;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240, IDescribe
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

        protected string _axisFilePath = $"{HseFilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{HseFilePathCommon.AGITO_FOLDER}{HseFilePathCommon.AXES_FOLDER}";
        protected string LogDataFilePath = $"{HseFilePathCommon.ESSENTIUM_FOLDER}{HseFilePathCommon.LOG_DATA_FOLDER}";
        private string _featuresPath = $"{HseFilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{HseFilePathCommon.FEATURES_FOLDER}";
        private PeripheralsMonitor _peripheralsController;

        private readonly object _lock = new object();
        private Stopwatch trendStopWatch = new Stopwatch();
        private Stopwatch _buildVolumeFanStopwatch = new Stopwatch();
        private BuildVolumeTemperatureClient _blowerController;
        private double _totalProbeSamples;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;
        private string resultsDir = "";


        private CancellationTokenSource[] ctSourceCanister;

        public static gRPCEventBridge Bridge;

        private GeneralMonitor Monitor;

        #endregion Members

        #region Properties


        // HSE 240 Properties

        public bool ToolHeadToggling => SwapAxis.SwapToolHeadList.Any(th => th.IsMoving);

        public bool ActiveToolHeadTrigger => SwapAxis.SwapToolHeadList[(int)_currentToolhead.ID].TouchSensor.GetState().ToLogicalState();

        public bool zWasManuallyZeroed { get; set; }

        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;

        public bool IsSynchronized => true;

        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsTouchDone => Messenger101.GetRegister<bool>(_currentToolhead.Reg_TouchDone.ToString());

        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(Registers240.Controller101.TOUCH_DONE_CAL);

        public double CalibrationMinZ { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers240.Controller101.MIN_Z_CAL)); set => Controller101.SetRegister(Registers240.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value)); }

        public double CalibrationProbeSource { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers240.Controller101.PROBE_SOURCE_CAL)); }



        public CalibrationSettings CalibrationSettings { get; set; }

        public override HardwareCollection HardwareDevices { get; }

        public DataManager DataManager => DataManager.Instance;

        public BuildVolumeBlowerSettings BuildVolumeBlowerSettings { get; private set; }

        public bool IsPrintDisconnected
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPrintDisconnection);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsPrintDisconnection, value);
        }

        public bool IsControlConfigured
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsControlConfigured);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsControlConfigured, value);
        }

        public bool IsCalibrated
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsCalibrated);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsCalibrated, value);
        }

        public bool IsPaused
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPaused);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsPaused, value);
        }

        public bool IsPreHeated
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPreHeated);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsPreHeated, value);
        }

        public bool IsPrintAborted
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPrintAborted);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsPrintAborted, value);
        }

        public bool IsPrintDone
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPrintDone);

            set => Messenger101.SetRegister<bool>(Registers240.Controller101.IsPrintDone, value);
        }

        private const long PowerFailUniqueValue = 0x11223344332211;
        private bool _IsPowerFail = false;                          // Assume no power failure
        public bool IsPowerFail
        {
            get
            {
                long CurrentValue = Messenger101.GetRegister<long>(Registers240.Controller101.IsPowerFail);
                if (CurrentValue != PowerFailUniqueValue)
                {
                    _IsPowerFail = true;
                    Messenger101.SetRegister<long>(Registers240.Controller101.IsPowerFail, PowerFailUniqueValue);
                }
                return _IsPowerFail;
            }
        }

        public bool IsHVEnabled => !(T0.X as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2) && !(T0.Y as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2) && !(T0.Z as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2);

        public bool IsCommutated
        {
            get
            {
                return T0.X.IsCommutated && T0.Y.IsCommutated;
            }
        }

        public bool IsHomed
        {
            get
            {
                return (T0.X as Axis).IsHomeSuccessful && (T0.Y as Axis).IsHomeSuccessful && (T0.Z as Axis).IsHomeSuccessful;
            }
        }

        public bool IsNozzlesOk { get; set; } = true;
        public bool IsMaterialOk { get; set; } = true;
        public bool IsBedOk { get; set; } = true;

        #endregion Properties

        #region Constructor

        public Hse240()
        {
            Monitor = new GeneralMonitor();
            HardwareDevices = DataManager.Instance.Peripherals;

            _eventSettingsCommon = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}");
            _statusSettings = StatusSettings.Load($"{ConfigFilePath}{FileNames.STATUS_PARAMS}");

            MinUserProgramVersion = Versions.MinUp;
            MinFirmwareVersion = Versions.MinFw;

            Bridge = new gRPCEventBridge("Hse240", EventContainers);

            Build();
            ctSourceCanister = new CancellationTokenSource[SmartFeeder.NumberOfCanisters];
            initEventProcessor.DoSoftInit();
        }

        #endregion Constructor

        #region Methods

        #region Public

        /// <summary>
        /// Returns versions dictionary
        /// </summary>
        /// <returns></returns>
        public override Dictionary<string, Version> GetVersions()
        {

            var versions = new Dictionary<string, Version>();
            if (IsConnected)
            {
                versions.Add("Controller", Controller101.FirmwareVersion);
                versions.Add("EssentiumFunction", GetEssentiumFirmwareVersion());
                versions.Add("UserPrograms", Controller101.UPManager.GetVersion());
            }
            if (DataManager.Instance.IoBoard.IsConnected())
            {
                //TODO : Update with IOBoardVersion After FirmWare Update
                var ioVersion = DataManager.Instance.IoBoard.GetVersion();
                try
                {
                    versions.Add("IOBoard", new Version(ioVersion));
                }
                catch
                {

                }
            }
            if (SmartFeeder.IsConnected)
            {
                versions.Add("FilamentFeed", SmartFeeder.GetVersion());
            }


            if (Hardware.Data.DataManager.Instance.IsPwmBoardConnected())
            {
                try
                {
                    int mayor = InterfaceBoard?.GetFirmwareRevisionInfo() ?? 0;
                    versions.Add("InterfaceBoard", new Version($"{mayor}.0.0"));
                }
                catch (Exception)
                {

                }
            }

            return versions;

        }

        /// <summary>
        /// Get all safety devices 
        /// </summary>
        public SafetyStatus SafetyStatus => IoBoardV1.Instance.GetSafetyFlags();

        public IOBoardStatus IOBoardStatus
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

        public void OpenDoor() => IoBoardV1.Instance.SetDoorPinState(DoorState.HIGH);
        public void CloseDoor() => IoBoardV1.Instance.SetDoorPinState(DoorState.LOW);

        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.MESSENGER_101}");
            Messenger101.MessageErrorEvent -= Messenger101_MessageErrorEvent;
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            _messengers = new List<Messenger> { Messenger101 };
        }

        public override void CreateAxes()
        {
            X0 = new AgitoMainAxis(Settings.X0.Load($"{_axisFilePath}{FileNames.X}").Backup().Save().Cast(), Messenger101);
            Y0 = new AgitoMainAxis(Settings.Y0.Load($"{_axisFilePath}{FileNames.Y}").Backup().Save().Cast(), Messenger101);
            Z0 = new AgitoMainAxis(Z1.Load($"{_axisFilePath}{FileNames.Z}").Backup().Save().Cast(), Messenger101);
            E0 = new AgitoExtruder(Settings.E0.Load($"{_axisFilePath}{FileNames.E}").Backup().Save().Cast(), Messenger101);
            H0 = new AgitoHeater(Settings.H0.Load($"{_axisFilePath}{FileNames.H0}").Backup().Save().Cast(), Messenger101);
            H1 = new AgitoHeater(Settings.H1.Load($"{_axisFilePath}{FileNames.H1}").Backup().Save().Cast(), Messenger101);

            // Create Calibration Axes
            X0.Reg_StartMaxLimitRoutine = new Register(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_X);
            Y0.Reg_StartMaxLimitRoutine = new Register(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Y);
            Z0.Reg_StartMaxLimitRoutine = new Register(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Z);
            X0.Reg_SampleMaxLimit = new Register(Registers240.Controller101.SAMPLE_MAX_LIMIT_X);
            Y0.Reg_SampleMaxLimit = new Register(Registers240.Controller101.SAMPLE_MAX_LIMIT_Y);
            Z0.Reg_SampleMaxLimit = new Register(Registers240.Controller101.SAMPLE_MAX_LIMIT_Z);
        }

        public override void CreateAxesList()
        {
            Controller101Axes = new List<Axis> { X0, Y0, Z0, E0, H0, H1 };
            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z0 };
            Heaters = new List<AgitoHeater> { H0, H1 };
            Extruders = new List<AgitoExtruder> { E0 };
        }

        public override void CreateControllers()
        {
            Controller101 = ControllerFactory.Instance.Create($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controllers = new List<Controller> { Controller101 };
        }

        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(Registers240.Controller101.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Registers240.Controller101.EXTRUDER_KVALUE_E0);
            E0.CncMotionMode = new Register(Registers240.Controller101.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Registers240.Controller101.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Registers240.Controller101.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Registers240.Controller101.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(Registers240.Controller101.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();

            H0.Reg_AboveTemperature = new Register(Registers240.Controller101.ABOVE_TEMPERATURE_H0);
            H0.Reg_MaxLimit = new Register(Registers240.Controller101.TEMPERATURE_MAX_LIMIT_H0);
            H0.Reg_MinLimit = new Register(Registers240.Controller101.TEMPERATURE_MIN_LIMIT_H0);
            H0.Reg_Temperature = new Register(Registers240.Controller101.TEMPERATURE_H0);
            H0.Reg_TemperatureReference = new Register(Registers240.Controller101.TEMPERATURE_REFERENCE_H0);
            H0.Reg_TemperatureSetFlag = new Register(Registers240.Controller101.TEMPERATURE_SET_FLAG_H0);
            H0.Reg_Kp = new Register(Registers240.Controller101.KP_H0);
            H0.Reg_Ki = new Register(Registers240.Controller101.KI_H0);
            H0.Reg_Kd = new Register(Registers240.Controller101.KD_H0);
            H0.Reg_FFW = new Register(Registers240.Controller101.FEED_FORWARD_COMPENSATION_H0);
            H0.SetRegisters();

            H1.Reg_AboveTemperature = new Register(Registers240.Controller101.ABOVE_TEMPERATURE_H1);
            H1.Reg_MaxLimit = new Register(Registers240.Controller101.TEMPERATURE_MAX_LIMIT_H1);
            H1.Reg_MinLimit = new Register(Registers240.Controller101.TEMPERATURE_MIN_LIMIT_H1);
            H1.Reg_Temperature = new Register(Registers240.Controller101.TEMPERATURE_H1);
            H1.Reg_TemperatureReference = new Register(Registers240.Controller101.TEMPERATURE_REFERENCE_H1);
            H1.Reg_TemperatureSetFlag = new Register(Registers240.Controller101.TEMPERATURE_SET_FLAG_H1);
            H1.Reg_Kp = new Register(Registers240.Controller101.KP_H1);
            H1.Reg_Ki = new Register(Registers240.Controller101.KI_H1);
            H1.Reg_Kd = new Register(Registers240.Controller101.KD_H1);
            H1.Reg_FFW = new Register(Registers240.Controller101.FEED_FORWARD_COMPENSATION_H1);
            H1.SetRegisters();

            //Initialize CNC Axes
            Controller101.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };
        }

        public override void CreateGcodes()
        {
            // Create base G/M/Tcodes
            base.CreateGcodes();

            // Create insances of machine specific gcode classes
            Gcode1 G1 = new Gcode1();
            Gcode12 G12 = new Gcode12();
            Gcode27 G27 = new Gcode27();
            // Add machine specific gcodes to dictionary
            Codes.Add("G1", G1);
            Codes.Add("G12", G12);
            Codes.Add("G27", G27);
            // Create instances of machine specific mcode classes  
            Mcode107 M107 = new Mcode107(_toolHeads);


            // Add machine specific mcodes to dictionary
            Codes.Add("M107", M107);

            // Remove Unsupported MCodes
            Codes.Remove("M400");

            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            TCode0 T0 = new TCode0();
            TCode1 T1 = new TCode1();
            // Add machine specific mcodes to dictionary
            Codes.Add("T0", T0);
            Codes.Add("T1", T1);


            // ----------- Peripheral Mcode register dictionary -----------// 
            PeripheralMCode.Add(107, M107);
        }

        public override void CreateToolHead()
        {
            var settingsT0 = ToolheadT0Settings.Load($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_0}").Backup().Save();
            var settingsT1 = ToolheadT1Settings.Load($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}").Backup().Save();

            var swapT0 = new SwapToolhead(Messenger101)
            {
                PrintAngle_Reg = new Register(Registers240.Controller101.T0_PrintAngle),
                StartHome_Reg = new Register(Registers240.Controller101.T0_StartHome),
                StartPrintMode_Reg = new Register(Registers240.Controller101.T0_StartPrintMode),
                StartTouchMode_Reg = new Register(Registers240.Controller101.T0_StartTouchMode),
                PreloadAngle_Reg = new Register(Registers240.Controller101.T0_PreloadAngle),
                JamRecover_Reg = new Register(Registers240.Controller101.T0_JamRecover),
                JamRecoverDistance_Reg = new Register(Registers240.Controller101.T0_JamRecoverDistance),
                FlagLifted_Reg = new Register(Registers240.Controller101.T0_FlagLifted),
                StartFlagLift_Reg = new Register(Registers240.Controller101.T0_StartFlagLift)
                //TouchSensor = new DigitalInput(new Axis((PortId)System.Enum.Parse(typeof(PortId), T0.Settings.TouchSensorPort.ToString()), Messenger101), T0.Settings.TouchSensorInputNum) // Gets swap axis Touch sensor PortID from configs.
            };

            var swapT1 = new SwapToolhead(Messenger101)
            {
                PrintAngle_Reg = new Register(Registers240.Controller101.T1_PrintAngle),
                StartHome_Reg = new Register(Registers240.Controller101.T1_StartHome),
                StartPrintMode_Reg = new Register(Registers240.Controller101.T1_StartPrintMode),
                StartTouchMode_Reg = new Register(Registers240.Controller101.T1_StartTouchMode),
                PreloadAngle_Reg = new Register(Registers240.Controller101.T1_PreloadAngle),
                JamRecover_Reg = new Register(Registers240.Controller101.T1_JamRecover),
                JamRecoverDistance_Reg = new Register(Registers240.Controller101.T1_JamRecoverDistance),
                FlagLifted_Reg = new Register(Registers240.Controller101.T1_FlagLifted),
                StartFlagLift_Reg = new Register(Registers240.Controller101.T1_StartFlagLift)
                //TouchSensor = new DigitalInput(new Axis((PortId)System.Enum.Parse(typeof(PortId), T1.Settings.TouchSensorPort.ToString()), Messenger101), T1.Settings.TouchSensorInputNum) // Gets swap axis Touch sensor PortID from configs.
            };

            SwapAxis = new SwapAxis(PortId.G, Messenger101, new List<ISwapToolhead> { swapT0, swapT1 })
            {
                FastHome_Reg = new Register(Registers240.Controller101.FastHome),
                SlowHome_Reg = new Register(Registers240.Controller101.SlowHome),
                SwapSpeed_Reg = new Register(Registers240.Controller101.SwapSpeed),
                BackLashCompensation_Reg = new Register(Registers240.Controller101.SwapBacklashCompensation),
                ActiveHead_Reg = new Register(Registers240.Controller101.ACTIVE_TOOL_HEAD),
                JamRecoverSpeed_Reg = new Register(Registers240.Controller101.JamRecoverSpeed),
                T0_JamRecoverDistance_Reg = new Register(Registers240.Controller101.T0_JamRecoverDistance),
                T1_JamRecoverDistance_Reg = new Register(Registers240.Controller101.T1_JamRecoverDistance),
                DitherSpeed_Reg = new Register(Registers240.Controller101.DitherSpeed),
                DitherAmplitude_Reg = new Register(Registers240.Controller101.DitherAmplitude),
                DitherWait_Reg = new Register(Registers240.Controller101.DitherWait),
                SwapMaxTries_Reg = new Register(Registers240.Controller101.SwapMaxTries),
                Dither_Reg = new Register(Registers240.Controller101.Dither),
                SlowFlagLift_Reg = new Register(Registers240.Controller101.SlowFlagLift),
            };

            var partFanT0 = new AgitoSlowPwm(Messenger101, new Register(Registers240.Controller101.PART_FAN_T0_ENABLE), new Register(Registers240.Controller101.PART_FAN_T0_DUTY));

            T0 = new AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis as Axis }, E0, H0, partFanT0, settingsT0);
            T0.Reg_StartTouchRoutine = new Register(Registers240.Controller101.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(Registers240.Controller101.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(Registers240.Controller101.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(Registers240.Controller101.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Registers240.Controller101.HOZZLE_CTE_DEN_T0);
            T0.Reg_RefTemp = new Register(Registers240.Controller101.HOZZLE_REF_TEMP_T0);

            var partFanT1 = new AgitoSlowPwm(Messenger101, new Register(Registers240.Controller101.PART_FAN_T1_ENABLE), new Register(Registers240.Controller101.PART_FAN_T1_DUTY));

            T1 = new AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis as Axis }, E0, H1, partFanT1, settingsT1);
            T1.Reg_StartTouchRoutine = new Register(Registers240.Controller101.START_TOUCH_ROUTINE_T1);
            T1.Reg_TouchDone = new Register(Registers240.Controller101.TOUCH_DONE_T1);
            T1.Reg_TouchSample = new Register(Registers240.Controller101.SAMPLE_T1);
            T1.Reg_HozzleCTE_Num = new Register(Registers240.Controller101.HOZZLE_CTE_NUM_T1);
            T1.Reg_HozzleCTE_Den = new Register(Registers240.Controller101.HOZZLE_CTE_DEN_T1);
            T1.Reg_RefTemp = new Register(Registers240.Controller101.HOZZLE_REF_TEMP_T1);

            SwapAxis.SwapToolHeadList[0].TouchSensor = new AgitoDigitalInput(new Axis((PortId)Enum.Parse(typeof(PortId), T0.Settings.TouchSensorPort.ToString()), Messenger101), T0.Settings.TouchSensorInputNum);
            SwapAxis.SwapToolHeadList[1].TouchSensor = new AgitoDigitalInput(new Axis((PortId)Enum.Parse(typeof(PortId), T1.Settings.TouchSensorPort.ToString()), Messenger101), T1.Settings.TouchSensorInputNum);

            _toolHeads.Add(T0);
            _toolHeads.Add(T1);
        }

        public override void CreatePeripherals()
        {
            //Configure Calibration Sensor
            var calSensorConfig = CalibrationSensorSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_SENSOR_CONFIG}");

            var calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new AgitoDigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            var softEnablePort = Controller101Axes.First(a => a.PortIdChar == SoftEnableSettings.SoftEnablePort);
            SoftEnable = new AgitoDigitalOutput(softEnablePort, SoftEnableSettings.SoftEnableOutput);

            var config = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}").Save();
            SmartFeeder = new ClearCoreSmartFeeder(config.IpAddress, config.port, config.NumberOfCanisters, config.DisableHeadSwitches)
            {
                AntiWindupThreashold = config.AntiWindupThreashold,
                FeedSpeed = config.FeedSpeed,
                Ki = config.Ki,
                MaxIntegral = config.MaxIntegral,
                TorqueSetPoint = config.TorqueSetPoint,
                PulsesPerMM_Denominator = config.PulsesPerMM_Denominator,
                PulsesPerMM_Numerator = config.PulsesPerMM_Numerator,
                TorqueThreshold = config.TorqueThreshold
            };
        }

        public override void CreateParameters()
        {
            AgitoSettings = AgitoSettings.Load($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.AGITO_PARAMS}").Backup().Save();
            BedMapResults = BedMapResultSettings.Load($"{ConfigFilePath}{FileNames.BED_MAP_RESULTS}").Backup().Save();
            BedMapSettings = Settings.BedMapSettings.Load($"{base.ConfigFilePath}{FileNames.BED_MAPPING_PARAMS}").Backup().Save();
            EventSettings = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}").Backup().Save();
            UserSettings = UserSettingsCommon.Load($"{ConfigFilePath}{FileNames.USER_PARAMS}").Backup().Save();
            BedSettings = Settings.BedSettings.Load($"{base.ConfigFilePath}{FileNames.BED_PARAMS}").Backup().Save();
            CncSettings = CncSettingsCommon.Load($"{ConfigFilePath}{FileNames.CNC_PARAMS}").Backup().Save();
            SoftEnableSettings = SoftEnableSettings.Load($"{_featuresPath}{FileNames.MACHINE_SOFT_ENABLE_CONFIG}").Backup().Save();
            CalibrationSettings = CalibrationSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_PARAMS}").Backup().Save();
            BuildVolumeHeaterSettings = BuildVolumeHeaterSettings.Load($"{_featuresPath}{FileNames.BUILD_VOLUME_HEATER_CONFIG}").Backup().Save();
            BuildVolumeBlowerSettings = BuildVolumeBlowerSettings.Load($"{_featuresPath}{FileNames.BUILD_VOLUME_BLOWER_CONFIG}").Backup().Save();
        }

        public override void CreateStatus()
        {
            base.CreateStatus();

            // Instiate
            ToolHeadStatusList = new List<IToolStatus>();

            var toolHeadStatus = new Hse240ToolheadStatus(_toolHeads);

            ToolHeadStatusList.Add(toolHeadStatus);
            _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());

            //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
            var toolHeadAlarms = new Hse240ToolheadAlarms(_toolHeads);

            ToolHeadAlarmsList.Add(toolHeadAlarms);
            _alarmsMonitor.agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());

            // Add all product specific MotorStatus
            CNCStatus = new AgitoCncStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCncStatus).CreateStatusList());

            //SwapAxisStatus = new AgitoSwapAxisStatus(SwapAxis);
            //_statusMonitor.agitoStatusItems.AddRange((SwapAxisStatus as AgitoSwapAxisStatus).CreateStatusList());

            CreatePeripheralStatus();

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }

        public override void AbortCalibrationRoutine()
        {
            _mre.Reset();

            // Reset position limits if aborted.
            SetDefaultLimits();

            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_T0, false);
            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_T1, false);
            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_CAL, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_X, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Y, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Z, false);
        }
        public override void StartStatusMonitor()
        {
            base.StartStatusMonitor();
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_COUNTER, 0);
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_ALARM, 0);
        }

        /// <summary>
        /// Routine to sample using the <paramref name="toolHead"/> sensors or the calibration sensor depending of <paramref name="isCalibration"/>
        /// Reminder: Set appropriate Z min limit before using this routine
        /// </summary>
        /// <param name="toolHead"></param>
        /// <param name="isCalibration"></param>
        /// <returns></returns>
        public TouchRoutineResult StartTouchRoutine(int toolHead = -1, bool isCalibration = false)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            var touchRoutine_Reg = isCalibration ? Registers240.Controller101.START_TOUCH_ROUTINE_CAL : currentToolhead.Reg_StartTouchRoutine.ToString();

            // Verify active touch sensor state before touch sequence starts
            if (SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState().ToLogicalState() && !SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].FlagLifted)
            {
                return TouchRoutineResult.SensorStuckError;
            }

            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            // Enable swap axis to make sure the cam is rigid
            (SwapAxis as Axis).Enable();

            Logger.WriteInfo($"Starting {(isCalibration ? "Calibration" : "Toolhead" + currentToolhead.ID.ToString() + " Touch")} Routine");
            Z0.Enable();
            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister(touchRoutine_Reg, true);
            Thread.Sleep(100);
            Logger.WriteInfo("Probing");

            Task task = Task.Run(() =>
            {
                while (Controller101.GetRegister<bool>(touchRoutine_Reg))
                {
                    Task.Delay(100).Wait();
                    var sensorState = isCalibration ? CalibrationSensor.GetState() : SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState();
                    Logger.WriteInfo($"Sensor Value: {sensorState.ToLogicalState()}");
                }
            });

            if (!task.Wait((int)EventSettings.TimeOut_TouchSensor))
            {
                return TouchRoutineResult.TimeoutError;
            }

            TriggerSourceType touchSource = GetCalibrationTouchSource();
            Logger.WriteInfo($" Source: {touchSource}");

            switch (touchSource)
            {
                case TriggerSourceType.SOURCE_T0:
                case TriggerSourceType.SOURCE_T1:
                case TriggerSourceType.SOURCE_CALIBRATION:
                case TriggerSourceType.SOURCE_T0 | TriggerSourceType.SOURCE_T1:
                case TriggerSourceType.SOURCE_T0 | TriggerSourceType.SOURCE_CALIBRATION:
                case TriggerSourceType.SOURCE_T1 | TriggerSourceType.SOURCE_CALIBRATION:
                case TriggerSourceType.SOURCE_T0 | TriggerSourceType.SOURCE_T1 | TriggerSourceType.SOURCE_CALIBRATION:
                    break;
                case TriggerSourceType.SOURCE_ZMIN:
                    return isCalibration ? TouchRoutineResult.Successful : TouchRoutineResult.LimitError;
                default:
                    return TouchRoutineResult.NotSuccessful;
            }

            return TouchRoutineResult.Successful;
        }

        public bool GetIsTouchActive(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            return Controller101.GetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString());
        }

        public double GetCalibrationTouchSample()
        {
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers240.Controller101.SAMPLE_CAL));
        }

        public TriggerSourceType GetCalibrationTouchSource()
        {
            return (TriggerSourceType)(object)Controller101.GetRegister<int>(Registers240.Controller101.PROBE_SOURCE_CAL);
        }

        public void StartABL()
        {
            Park();
            var bedSupportLeft = (BedSettings as BedSettings).BedSupportLeft;
            var bedSupportCenter = (BedSettings as BedSettings).BedSupportCenter;
            var bedSupportRight = (BedSettings as BedSettings).BedSupportRight;
            var pitch = (BedSettings as BedSettings).AdjustmentScrewPitch;
            var tolerance = (BedSettings as BedSettings).BedLevelTolerance;

            Logger.WriteDebug($"Starting manual bed level routine.");

            var Z1 = SampleBedPoint(bedSupportLeft);
            var Z2 = SampleBedPoint(bedSupportCenter);
            var Z3 = SampleBedPoint(bedSupportRight);

            Logger.WriteDebug($"Done probing bed.");
            Logger.WriteDebug($"Z1: {Z1} [mm].");
            Logger.WriteDebug($"Z2: {Z2} [mm].");
            Logger.WriteDebug($"Z3: {Z3} [mm].");

            // Calculate number of screw turns to plane bed.
            var Z1Turns = (Z2 - Z1) / pitch;
            var Z3Turns = (Z2 - Z3) / pitch;
            var range = Math.Max(Math.Abs(Z2 - Z1), Math.Abs(Z3 - Z1));

            if (range <= tolerance)
            {
                Logger.WriteDebug($"Bed Z points range of {range} [mm] is within spec of {tolerance} [mm]. No need to adjust.");
            }
            else
            {
                Logger.WriteDebug($"Bed Z points range of {range} [mm] is outside the spec {tolerance} [mm]. Please adjust bed and try again until bed within spec.");
                Logger.WriteDebug($"Adjust front left support by {Z1Turns} turns (Negative: CW, Positive: CCW).");
                Logger.WriteDebug($"Adjust front right support by {Z3Turns} turns (Negative: CW, Positive: CCW).");
            }
        }

        /// <summary>
        /// Does a single touch in center of bed to update Z zero, home position and limits.
        /// </summary>
        public override void BedHomeRoughTouch()
        {
            //TODO:  BedHomeRoughTouch is too different between HSE 280 and HSE 240, I added this not implemented as a reminder to check which is the best of the two -- JM
            //throw new NotImplementedException();
            if (zWasManuallyZeroed)
            {
                Logger.WriteDebug("You must home before performing Find Z Zero because you manually zeroed the bed.");
                return;
            }

            _mre.Set();

            // Park before entering
            Park();
            ActiveToolHeadId = 0;
            SwapToolhead((ToolHeadId)ActiveToolHeadId, SwapToolheadMode.TOUCH_MODE);

            Logger.WriteDebug($"Tool now in touch mode");

            _currentToolhead.X.Enable();
            _currentToolhead.Y.Enable();
            _currentToolhead.Z.Enable();

            Logger.WriteDebug($"X, Y, and Z motors enabled");

            // Heat hozzle to reference temp to account for thermal expansion
            double refTemp = UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()];
            _toolHeads[ActiveToolHeadId].Heater.SetTemp(refTemp);
            _toolHeads[ActiveToolHeadId].Heater.Enable();
            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            Logger.WriteDebug($"Tool heating up");

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[ActiveToolHeadId].Heater.GetTemp() - _toolHeads[0].Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100)) return;
            }

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            Logger.WriteDebug($"Topo Disabled");

            // Open up negative position limit on Z axis during ABL.
            _currentToolhead.Z.SetPositionLimits(BedSettings.MinZ, _currentToolhead.Z.MaxPositionLimit);

            // Move to Z start postion
            _currentToolhead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);
            while (_currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return;
            }
            if (!_mre.WaitOne(100)) return;

            // Move to XY start postion
            _currentToolhead.X.MoveAbsolute(position: BedSettings.RoughTouchPosition[0], speed: BedSettings.RoutineXYSpeed);
            _currentToolhead.Y.MoveAbsolute(position: BedSettings.RoughTouchPosition[1], speed: BedSettings.RoutineXYSpeed);

            while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return;
            }
            if (!_mre.WaitOne(100)) return;

            // Start touch routine and abort if it has failed
            var result = StartTouchRoutine(ActiveToolHeadId);
            if (CheckTouchSensorError(result, "Bed Home Rough Touch")) return;

            if (!_mre.WaitOne(100)) return;

            double sample = GetTouchSample();
            double printSurfaceOffset = sample + _currentToolhead.ToolOffset;

            if (Math.Abs(printSurfaceOffset) > BedSettings.MaxOffsetCompensationLimit)
            {
                string location = "Bed Home Rough Touch";
                string message = $"Rough Touch Error: Offset exceeds limit: Z1:{printSurfaceOffset:F2}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.AXES_NON_CRITICAL_ERROR, location, message));

                // Restore position limits on Z axis before terminating execution
                _currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, _currentToolhead.Z.MaxPositionLimit);
                return;
            }

            // Restore position limits on Z axis
            _currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, _currentToolhead.Z.MaxPositionLimit);

            // Verify new home position
            _currentToolhead.Z.HomePosition -= printSurfaceOffset;
            Z1 zSettings = Z1.Load($"{_axisFilePath}{FileNames.Z}");

            if (Math.Abs(BedSettings.HomePositionNominal - _currentToolhead.Z.HomePosition) > BedSettings.HomePositionTolerance)
            {
                _currentToolhead.Z.HomePosition += printSurfaceOffset; // Restore previous home position before erroring out
                string location = "Bed Home Rough Touch";
                string message = $"Rough Touch Error: Home position out of range: Z1: error = {Math.Abs(zSettings.HomePosition - _currentToolhead.Z.HomePosition):F2}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.AXES_NON_CRITICAL_ERROR, location, message));
            }

            // Save new home position
            zSettings.HomePosition = _currentToolhead.Z.HomePosition;
            zSettings.Save();

            // Apply the offset
            _currentToolhead.Z.Disable();
            _currentToolhead.Z.SetPosition(_currentToolhead.Z.Position - printSurfaceOffset);
            _currentToolhead.Z.Enable();

            // Set the ref temp for CTE in the user programs if this routine runs. 
            Controller101.SetRegister(_currentToolhead.Reg_RefTemp.ToString(), (int)refTemp);

            _currentToolhead.Z.MoveAbsolute(BedSettings.SafeDistance, BedSettings.RoutineZSpeed);
            while (_currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return;
            }
            if (!_mre.WaitOne(100)) return;
        }

        /// <summary>
        /// Bed map for given tool head in a grid based on config parameters.
        /// </summary>
        /// <param name="toolHead"></param>
        public override void BedMapping(int toolHead = 0)
        {
            _mre.Set();

            // Park before entering
            Park();

            SwapToolhead((ToolHeadId)toolHead, SwapToolheadMode.TOUCH_MODE);

            var refTemp = UserSettings.ToolheadStandbyTemps[toolHead];

            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[toolHead].Heater.SetTemp(refTemp);
            _toolHeads[toolHead].Heater.Enable();
            _toolHeads[toolHead].Extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[toolHead].Heater.GetTemp() - _toolHeads[toolHead].Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100))
                {
                    return;
                }
            }

            // Set X grid start parameter based on head
            var startX = ToolHeads[toolHead].MappingXStart;
            var startY = BedMapSettings.MappingGridStartY;
            var startZ = BedMapSettings.MappingGridStartZ;
            var minZ = BedMapSettings.MinZ;
            var xInc = BedMapSettings.IncrementX;
            var yInc = BedMapSettings.IncrementY;
            var xN = BedMapSettings.GridNxM[0];
            var yN = BedMapSettings.GridNxM[1];
            var zN = 2;
            var mapCount = (xN + 2) * yN * zN;

            if (mapCount > 500)
            {
                AbortCalibrationRoutine();
                string location = "Bed Mapping";
                string message = $"Number of points in map exceeds 500. Must be less than 500.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CRITICAL_ERRORS, location, message));
                return;
            }

            TopoEnable = TopoEnable == TopoState.Disabled ? TopoState.Disabled : TopoState.DisableHead;

            MoveToPoint(startX, startY, BedMapSettings.SafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                {
                    return;
                }
            }
            if (_mre.WaitOne(100) == false)
            {
                return;
            }

            ToolHeads[toolHead].Z.MoveAbsolute(BedMapSettings.SafeDistance, BedMapSettings.RoutineZSpeed);

            while (Z0.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
            {
                return;
            }

            // Start grid point aquisition.
            var gpResults = GridProbe((startX, startY, startZ), (xInc, yInc), (xN, yN), 1, minZ, toolHead, false, "", true);

            // Move Z down to avoid collision with calibration sensor.
            ToolHeads[toolHead].Z.MoveAbsolute(BedMapSettings.SafeDistance, BedMapSettings.RoutineZSpeed);
            while (Z0.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                {
                    return;
                }
            }

            if (_mre.WaitOne(100) == false)
            {
                return;
            }

            // Reset position limits.
            SetDefaultLimits();

            if (!gpResults.Aborted)
            {
                // Write out Bed Map results to json object
                var bmResults = new List<double[]>();
                var xVal = 0.0;
                var yVal = startY;
                var hozzleOffset = 0.0;

                if (toolHead == 1)
                {
                    hozzleOffset = _toolHeads[1].Offsets[2];
                }

                for (var i = 0; i < gpResults.ProbeMatrix.RowCount; i++)
                {
                    xVal = startX;

                    for (var j = 0; j < gpResults.ProbeMatrix.ColumnCount; j++)
                    {
                        var tempPnt = new double[] { xVal, yVal, -gpResults.ProbeMatrix[i, j] - _currentToolhead.TriggerDistance + hozzleOffset };

                        bmResults.Add(tempPnt);
                        xVal += xInc;
                    }

                    yVal += yInc;
                }

                if (toolHead == 0)
                {
                    BedMapResults.BedMapResultsT0 = bmResults;
                }
                else if (toolHead == 1)
                {
                    BedMapResults.BedMapResultsT1 = bmResults;
                }
                else
                {
                    Logger.WriteDebug("Invalid toolhead input for writing output file. Contact Essentium");

                    return;
                }

                (BedMapResults as BedMapResultSettings).Save();

                TopoDataWrite(toolHead);

                // Set the ref temp for CTE in the user programs if this routine runs. 
                Controller101.SetRegister(_currentToolhead.Reg_RefTemp.ToString(), (int)refTemp);
            }
        }

        public override void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 0);

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1); // Controller101.Routines.pup2::topoEnable

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, 0); // Controller101.Routines.pup2::headErrMap
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1);

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, 1);
            }
        }

        /// <summary>
        /// Reads bed map data from config file and writes to allocated memory on controller, if writeToErrMap is true it will directly write data to the err map too.
        /// </summary>
        public void TopoDataWrite(int toolHead = 0)
        {
            // JJF -- There's also a TopoDataWrite that is in HseCommon but the implementations
            // are not identical. What do we want to do?

            var ErrMapInptsXAxis = new ErrorMapInputs();
            var ErrMapInptsYAxis = new ErrorMapInputs();
            var ErrMapInptsZAxis = new ErrorMapInputs();

            // Deserialize Json to read any updated map values.
            var currentBedMapValues = BedMapResultSettings.Load((BedMapResults as BedMapResultSettings).File);

            ErrMapInptsXAxis.PortID = (_toolHeads[toolHead].X as AgitoMainAxis).PortId;
            ErrMapInptsXAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsXAxis.StartPos = _toolHeads[toolHead].X.ConvertToCounts(_toolHeads[toolHead].MappingXStart);
            ErrMapInptsXAxis.NumberOfRows = BedMapSettings.GridNxM[0];
            ErrMapInptsXAxis.Increment = _toolHeads[toolHead].X.ConvertToCounts(BedMapSettings.IncrementX);

            ErrMapInptsYAxis.PortID = (_toolHeads[toolHead].Y as AgitoMainAxis).PortId;
            ErrMapInptsYAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsYAxis.StartPos = _toolHeads[toolHead].Y.ConvertToCounts(BedMapSettings.MappingGridStartY);
            ErrMapInptsYAxis.NumberOfRows = BedMapSettings.GridNxM[1];
            ErrMapInptsYAxis.Increment = _toolHeads[toolHead].Y.ConvertToCounts(BedMapSettings.IncrementY);

            ErrMapInptsZAxis.PortID = (_toolHeads[toolHead].Z as AgitoMainAxis).PortId;
            ErrMapInptsZAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsZAxis.StartPos = _toolHeads[toolHead].Z.ConvertToCounts(_toolHeads[toolHead].Offsets[2]);
            ErrMapInptsZAxis.NumberOfRows = 2;
            ErrMapInptsZAxis.Increment = _toolHeads[toolHead].Z.ConvertToCounts(BedMapSettings.ZTopoDisipationPosition);

            // This is to make room for the extra row of zeros.
            ErrMapInptsYAxis.NumberOfRows += 1;

            // Get the count of the full data table. Used to offset data index for Zeros tables.
            int mapCount = ErrMapInptsXAxis.NumberOfRows * ErrMapInptsYAxis.NumberOfRows * ErrMapInptsZAxis.NumberOfRows;
            if (mapCount > 500)
            {
                AbortCalibrationRoutine();
                string location = "Topo Data Write";
                string message = $"Number of points in map exceeds 500. Must be less than 500.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CRITICAL_ERRORS, location, message));
                return;
            }
            int Map0ZerosStartIndex = BedMapSettings.ErrMapStartIndexes[0] + mapCount;
            int Map1ZerosStartIndex = BedMapSettings.ErrMapStartIndexes[1] + mapCount;

            if (toolHead == 0)
            {
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_1, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_2, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_3, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

                Controller101.SetRegister(Registers240.Controller101.MAP0_START_POS_1, ErrMapInptsXAxis.StartPos);
                Controller101.SetRegister(Registers240.Controller101.MAP0_START_POS_2, ErrMapInptsYAxis.StartPos);
                Controller101.SetRegister(Registers240.Controller101.MAP0_START_POS_3, ErrMapInptsZAxis.StartPos);

                Controller101.SetRegister(Registers240.Controller101.MAP0_NUM_ROWS_1, ErrMapInptsXAxis.NumberOfRows);
                Controller101.SetRegister(Registers240.Controller101.MAP0_NUM_CLMNS_2, ErrMapInptsYAxis.NumberOfRows);
                Controller101.SetRegister(Registers240.Controller101.MAP0_NUM_LAYERS_3, ErrMapInptsZAxis.NumberOfRows);

                Controller101.SetRegister(Registers240.Controller101.MAP0_INCREMENT_1, ErrMapInptsXAxis.Increment);
                Controller101.SetRegister(Registers240.Controller101.MAP0_INCREMENT_2, ErrMapInptsYAxis.Increment);
                Controller101.SetRegister(Registers240.Controller101.MAP0_INCREMENT_3, ErrMapInptsZAxis.Increment);

                Controller101.SetRegister(Registers240.Controller101.MAP0_START_INDEX, BedMapSettings.ErrMapStartIndexes[0]);

                // Set index for zero map at the end of where the current map is stored. 
                Controller101.SetRegister(Registers240.Controller101.MAP0_ZEROS_START_INDEX, Map0ZerosStartIndex);
            }
            else if (toolHead == 1)
            {
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_1, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_2, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_3, (int)(_currentToolhead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

                Controller101.SetRegister(Registers240.Controller101.MAP1_START_POS_1, ErrMapInptsXAxis.StartPos);
                Controller101.SetRegister(Registers240.Controller101.MAP1_START_POS_2, ErrMapInptsYAxis.StartPos);
                Controller101.SetRegister(Registers240.Controller101.MAP1_START_POS_3, ErrMapInptsZAxis.StartPos);

                Controller101.SetRegister(Registers240.Controller101.MAP1_NUM_ROWS_1, ErrMapInptsXAxis.NumberOfRows);
                Controller101.SetRegister(Registers240.Controller101.MAP1_NUM_CLMNS_2, ErrMapInptsYAxis.NumberOfRows);
                Controller101.SetRegister(Registers240.Controller101.MAP1_NUM_LAYERS_3, ErrMapInptsZAxis.NumberOfRows);

                Controller101.SetRegister(Registers240.Controller101.MAP1_INCREMENT_1, ErrMapInptsXAxis.Increment);
                Controller101.SetRegister(Registers240.Controller101.MAP1_INCREMENT_2, ErrMapInptsYAxis.Increment);
                Controller101.SetRegister(Registers240.Controller101.MAP1_INCREMENT_3, ErrMapInptsZAxis.Increment);

                Controller101.SetRegister(Registers240.Controller101.MAP1_START_INDEX, BedMapSettings.ErrMapStartIndexes[1]);

                // Set index for zero map at the end of where the current map is stored. 
                Controller101.SetRegister(Registers240.Controller101.MAP1_ZEROS_START_INDEX, Map1ZerosStartIndex);
            }
            else
            {
                Logger.WriteError("Invalid head used for Topo Store Data. Data NOT stored");
                //RaiseHseWarning(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                return;
            }

            // Create zero map with same length as the actual bed map.
            List<double> fullBedMapDataTable = new List<double>(new double[mapCount]);
            int tableStartIndex;

            // First write zeros to data table on controller
            if (toolHead == 0)
                tableStartIndex = Map0ZerosStartIndex;
            else if (toolHead == 1)
                tableStartIndex = Map1ZerosStartIndex;
            else
            {
                Logger.WriteError("Invalid head chosen for Topo write.");
                return;
            }

            var decayThirdDimension = true;
            var forTopo = true;
            // Send data to controller
            int errMapZerosWriteState = (_currentToolhead.Z as AgitoMainAxis).ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex, decayThirdDimension, forTopo);

            if (errMapZerosWriteState == 0)
                Logger.WriteError("In Writing Zeros Error Map data table: number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapZerosWriteState == 1)
                Logger.WriteError("In Writing Zeros Error Map data table: All values for error map were not properly defined.");
            if (errMapZerosWriteState == 2)
                Logger.WriteError("In Writing Zeros Error Map data table: Axis still in motion when trying to write parameters.");


            // Now write the actual bed map data to controller
            List<double[]> headMap;
            // The trigger distance was already taken care of when storing the map in the Json, do not reapply.
            // Read in the latest bed map data based on current head.
            if (toolHead == 0)
            {
                headMap = currentBedMapValues.BedMapResultsT0;
                tableStartIndex = BedMapSettings.ErrMapStartIndexes[0];
            }
            else if (toolHead == 1)
            {
                headMap = currentBedMapValues.BedMapResultsT1;
                tableStartIndex = BedMapSettings.ErrMapStartIndexes[1];
            }
            else
            {
                Logger.WriteError("Invalid head chosen for Topo write.");
                return;
            }

            // Create list of Z component of bed map data. 
            List<double> bedMapGrid = new List<double>();
            foreach (double[] point in headMap)
            {
                bedMapGrid.Add(point[2]);
            }

            (_currentToolhead.Z as AgitoMainAxis).ErrorMap.currentHead = toolHead;

            // Create the full data set including row of padded zeros on both ends of the table in the X direction. As well as a second layer of zeros for decay. 
            fullBedMapDataTable = CreateBedMapDataTable(ErrMapInptsXAxis, ErrMapInptsYAxis, bedMapGrid);

            // Send the grid values to the controller. 
            int errMapWriteState = (_currentToolhead.Z as AgitoMainAxis).ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex, decayThirdDimension, forTopo);
            if (errMapWriteState == 0)
                Logger.WriteError("In Writing Error Map data table: Number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapWriteState == 1)
                Logger.WriteError("In Writing Error Map data table: All values for error map were not properly defined.");
            if (errMapWriteState == 2)
                Logger.WriteError("In Writing Error Map data table: Axis still in motion when trying to write parameters.");

        }

        /// <summary>
        /// Creates the full data set for bed mapping including row of padded zeros on the +Y end of map near the perge bucket.  
        /// As well as a second layer of zeros for decay, if chosen.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="bedMapData"></param>
        /// <param name="decayThirdDim"></param>
        /// <returns></returns>
        public override List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true)
        {
            // Insert zeros on +Y axis edges so that during an err map swap there are no discontinuities. 
            List<double> zeroEdge = new List<double>(ErrMapEncoder1.NumberOfRows); // Create row of zeros same length as the number of X rows
            // Tak this on the current map.
            // Map was stored in list in such a way that this ends up being a row of zeros in the back +Y of the bed. 
            bedMapData.AddRange(zeroEdge);

            if (decayThirdDim)
            {
                // Currently, this assumes there is only two layers of the 3D map.
                //  - First layer is the main 2D map.
                //  - Second layer is all zeros.
                //  - Any layer more than that will also be initialized t zeros.
                bedMapData.AddRange(Enumerable.Repeat(0.0, bedMapData.Count));
            }

            return bedMapData;
        }

        public override TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(Registers240.Controller101.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteError("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }

        /// <summary>
        /// Notes for entire routine are here:
        /// https://essentium3d.atlassian.net/l/cp/1V51uJeq
        /// </summary>
        /// <returns></returns>
        public (double, double, double) OffsetsAutoCalibrationRoutine()
        {
            _mre.Set();

            try
            {
                #region Setup

                // Initialize values we want calibrated
                double xT0, yT0, zT0;
                double xT1, yT1, zT1;

                // Start stopwatch to time calibration routine
                Stopwatch sw = new Stopwatch();
                sw.Start();

                Park();

                resultsDir = $"offcal{DateTime.Now:yyyy-MM-dd_HH-mm}";
                _totalHeadsCalibrating = 2;
                _currentProbeSample = 0;
                _currentHeadCalibrating = 0;
                OnRaiseCalibrationProgressUpdate();

                #endregion Setup

                #region T0 Calibration 

                // Move Z down to safe distance to avoid crashing
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, BedMapSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Park Head in X&Y 
                Console.WriteLine("Parking Heads");
                CurrentToolHead.X.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish
                while (CurrentToolHead.IsInMotion)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Preheat T0 to reference temp to account for thermal expansion
                Console.WriteLine("Heating T0");
                _toolHeads[0].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[0]);
                _toolHeads[0].Heater.Enable();
                _toolHeads[0].Extruder.Disable();

                // Set T0 to touch mode 
                Console.WriteLine($"Setting T0 to TOUCH MODE");
                SwapToolhead(ToolHeadId.T0, SwapToolheadMode.TOUCH_MODE);

                // Wait for T0 to reach temp
                while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Run T0 XYZ Calibration
                Console.WriteLine("Starting ToolHeadFlatAutoCalibration for T0");
                (xT0, yT0, zT0) = OffsetSamplingRoutine(0);
                if ((xT0, yT0, zT0) == (-1, -1, -1)) return (-1, -1, -1);
                Console.WriteLine($"Done Calibrating T0 {xT0} {yT0} {zT0}");

                // Disable T0 heater to avoid degredation of material
                _toolHeads[0].Heater.Disable();

                // Wait for T0 to cool before moving to T1
                if (!_mre.WaitOne(100))
                {
                    Logger.WriteError("Aborting");
                    return (-1, -1, -1);
                }

                #endregion T0 Calibration 

                #region T1 Calibration

                // Heat T1 to reference temp to account for thermal expansion
                Console.WriteLine("Heating T1");
                _toolHeads[1].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[1]);
                _toolHeads[1].Heater.Enable();
                _toolHeads[1].Extruder.Disable();

                // Move down to safe Z distance
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Set T1 to touch mode 
                Console.WriteLine($"Setting T1 to TOUCH MODE");
                SwapToolhead(ToolHeadId.T1, SwapToolheadMode.TOUCH_MODE);

                // Wait for T1 to reach temp
                while (Math.Abs(_toolHeads[1].Heater.GetTemp() - _toolHeads[1].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Run T1 XYZ Calibration.
                Console.WriteLine($"Starting ToolHeadFlatAutoCalibration for T1");
                (xT1, yT1, zT1) = OffsetSamplingRoutine(1);
                if ((xT1, yT1, zT1) == (-1, -1, -1)) return (-1, -1, -1);
                Console.WriteLine($"Done Calibrating T1 {xT1} {yT1} {zT1}");

                // Disable T1 heater to avoid degredation of material.
                _toolHeads[1].Heater.Disable();

                // Wait for heater to cool.
                if (!_mre.WaitOne(100))
                {
                    Logger.WriteDebug("Aborting");
                    return (-1, -1, -1);
                }

                #endregion T1 Calibration

                #region Calculate T1 Offset

                // Move Z down to safe distance to avoid crashing
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Park Head in X&Y
                Console.WriteLine("Routine over, parking head");
                CurrentToolHead.X.MoveAbsolute(_toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], _toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(_toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], _toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish
                while (CurrentToolHead.IsInMotion)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Stop timer when routine is done
                sw.Stop();

                // Print offset results of calibration routine
                Console.WriteLine("Centers:");
                Console.WriteLine($"T0: {xT0:F3} {yT0:F3}");
                Console.WriteLine($"T1: {xT1:F3} {yT1:F3}");
                Console.WriteLine("Offsets (T1 - T0):");
                Console.WriteLine($"x: {xT1 - xT0}");
                Console.WriteLine($"y: {yT1 - yT0}");
                Console.WriteLine($"z: {zT1 - zT0}");
                Console.WriteLine($"Time to calibrate: {sw.Elapsed:g}");

                // Return offsets
                var T1Offsets = (xT1 - xT0, yT1 - yT0, zT1 - zT0);
                _toolHeads[1].Offsets = new[] { xT1 - xT0, yT1 - yT0, zT1 - zT0 };
                SaveOffsets(T1Offsets);

                // Set the ref temp for CTE in the user programs if this routine runs. 
                _toolHeads.ForEach(t =>
                {
                    Controller101.SetRegister(t.Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.GetId()]);
                });

                return T1Offsets;

                #endregion Calculate T1 Offset
            }
            catch (Exception ex)
            {
                Logger.WriteError($"{ex}");
                Logger.WriteError("Error");
                return (-1, -1, -1);
            }
        }

        /// <summary>
        /// Save the tool offset found by the trigger distance calibration routine
        /// </summary>
        /// <param name="toolhead"></param>
        /// <param name="triggerDistance"></param>
        /// <exception cref="Exception"></exception>
        public void SaveToolOffset(int toolhead, double toolOffset)
        {
            var file = $"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

            switch (toolhead)
            {
                case 0:
                    {
                        var settings = ToolheadT0Settings.Load(file);

                        settings.ToolOffset = toolOffset;
                        settings.Save();

                        break;
                    }
                case 1:
                    {
                        var settings = ToolheadT1Settings.Load(file);

                        settings.ToolOffset = toolOffset;
                        settings.Save();

                        break;
                    }
                default:
                    {
                        throw new Exception($@"Encountered unsupported toolhead id {toolhead}");
                    }
            }

            Console.WriteLine(file);
        }

        /// <summary>
        /// Save the trigger distance found by the trigger distance calibration routine
        /// </summary>
        /// <param name="toolhead"></param>
        /// <param name="triggerDistance"></param>
        public void SaveTriggerDistance(int toolhead, double triggerDistance)
        {
            var file = $"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

            switch (toolhead)
            {
                case 0:
                    {
                        var settings = ToolheadT0Settings.Load(file);

                        settings.TriggerDistance = triggerDistance;
                        settings.Save();

                        break;
                    }
                case 1:
                    {
                        var settings = ToolheadT1Settings.Load(file);

                        settings.TriggerDistance = triggerDistance;
                        settings.Save();

                        break;
                    }
                default:
                    {
                        throw new Exception($@"Encountered unsupported toolhead id {toolhead}");
                    }
            }

            Console.WriteLine(file);
        }

        /// <summary>
        /// Save the center found by the offset calibration routine
        /// </summary>
        /// <param name="toolhead"></param>
        /// <param name="center"></param>
        public void SaveStartingCenter(int toolhead, (double, double, double) center)
        {
            var file = $"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

            switch (toolhead)
            {
                case 0:
                    {
                        var settings = ToolheadT0Settings.Load(file);

                        settings.CalibrationStartPoints[0] = center.Item1;
                        settings.CalibrationStartPoints[1] = center.Item2;
                        settings.CalibrationStartPoints[2] = center.Item3;
                        settings.Save();

                        break;
                    }
                case 1:
                    {
                        var settings = ToolheadT1Settings.Load(file);

                        settings.CalibrationStartPoints[0] = center.Item1;
                        settings.CalibrationStartPoints[1] = center.Item2;
                        settings.CalibrationStartPoints[2] = center.Item3;
                        settings.Save();

                        break;
                    }
                default:
                    {
                        throw new Exception($@"Encountered unsupported toolhead id {toolhead}");
                    }
            }
        }

        /// <summary>
        /// Probe space in a n*
        /// </summary>
        /// <param name="startCord">Initial coordinates for probe</param>
        /// <param name="increments">Tuple for x and y increment distance</param>
        /// <param name="nxn">Tuple for the number of probes in x and y</param>
        /// <param name="nSamples">integer for how many sample probes to take at each location and average</param>
        /// <param name="minZ">distance to end probe and return min height</param>
        /// <param name="toolHead">toolhead to perform probe on</param>
        /// <param name="dumpToCsv">if specified, a csv will be output to the LoggingData folder with the formatted data</param>
        /// <param name="filenamePrefix">a string which will be prepended to csv filename</param>
        /// <returns>Returns GridProbeResult containing matrix and list of sampled points</returns>
        public GridProbeResult GridProbe((double, double, double) startCord, (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1, bool dumpToCsv = false, string filenamePrefix = "", bool isBedMapping = false)
        {
            (var startX, var startY, var startZ) = startCord;
            (var incX, var incY) = increments;
            (var numX, var numY) = nxn;

            var currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            var rawSamples = new List<(double, double, double, TriggerSourceType)>();
            var avgSamples = new List<(double, double, double, TriggerSourceType)>();
            var samples = new DenseMatrix(numY, numX);

            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                var location = "Grid Probe";
                var message = $"Z axis not syncronized.";

                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, location, message));

                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
            }

            _mre.Set();

            var safeDistance = 0.00;
            var routineZSpeed = 0.00;
            var routineXYSpeed = 0.00;

            if (isBedMapping)
            {
                Z0.MinPositionLimit = minZ; // Touch Routine stops in Reverse Limit + 500 counts
                safeDistance = BedMapSettings.SafeDistance;
                routineXYSpeed = BedMapSettings.RoutineXYSpeed;
                routineZSpeed = BedMapSettings.RoutineZSpeed;
            }
            else
            {
                //CalibrationMinZ = startZ + minZ;
                //Z0.MinPositionLimit = Math.Min(CalibrationMinZ - 0.5, 0); // Give some room for the routine to overshoot and do not allow to reach 0 mm
                safeDistance = CalibrationSettings.SafeDistance;
                routineXYSpeed = CalibrationSettings.RoutineXYSpeed;
                routineZSpeed = CalibrationSettings.RoutineZSpeed;
            }

            // If not called from bed mapping, move away in Z
            if (!isBedMapping)
            {
                currentToolhead.Z.MoveRelative(Directions.POSITIVE, safeDistance,
                routineZSpeed);

                while (currentToolhead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                    {
                        return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }
            }
            else
            {
                // Setup information to hand to Thales
                BedMappingPoints.Edited = true;
                BedMappingPoints.Values.Clear();
                BedMappingResults.Values.Clear();

                for (int x = 0; x < numX; x++)
                {
                    for (var y = 0; y < numY; y++)
                    {
                        var xc = startX + incX * x;
                        var yc = startY + incY * y;

                        if (x % 2 != 0 && y < numY)
                        {
                            yc = startY + incY * (numY - y - 1);
                        }

                        BedMappingPoints.Values.Add(new GoToPoint()
                        {
                            X = (int)xc,
                            Y = (int)yc,
                            Z_Safe = (int)safeDistance,
                            Sample = false
                        });
                    }
                }
            }

            Logger.WriteDebug($"Starting At: {startX} {startY}");

            currentToolhead.X.MoveAbsolute(startX, routineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, routineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                }
            }

            Thread.Sleep(500);

            // point count
            var n = 0;

            _currentProbeSample = 0;
            _totalProbeSamples = numX * numY * nSamples;

            OnRaiseCalibrationProgressUpdate();

            // Do X points slow
            for (int x = 0; x < numX; x++)
            {
                // Do Y points fast
                for (int y = 0; y < numY; y++)
                {
                    currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                    while (currentToolhead.Z.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }

                    // calculated coordinates to avoid noise from servo system
                    var xc = startX + incX * x;
                    var yc = startY + incY * y;

                    if (x % 2 != 0 && y < numY)
                    {
                        yc = startY + incY * (numY - y - 1);
                    }

                    var cumsum = 0.0;
                    TriggerSourceType source = default;
                    // multi-sample point
                    for (var s = 0; s < nSamples; s++)
                    {
                        n += 1;

                        _currentProbeSample = n;

                        OnRaiseCalibrationProgressUpdate();

                        Logger.WriteDebug($"Sample {n} of {numX * numY * nSamples}");

                        // Start touch routine and abort if it has failed
                        var result = StartTouchRoutine(toolHead, isCalibration: !isBedMapping);

                        if (CheckTouchSensorError(result, "Grid Probe"))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };


                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        var sample = GetCalibrationTouchSample();
                        source = GetCalibrationTouchSource();

                        Logger.WriteDebug($"Sample @ ({xc:F3} {yc:F3}): {sample:F3} type: {source}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add((xc, yc, sample, source));

                        if (x % 2 == 0)
                        {

                            samples[y, x] = sample;
                        }
                        else
                        {
                            samples[numY - y - 1, x] = sample;
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }
                    }

                    if (isBedMapping)
                    {
                        BedMappingResults.Values.Add(new Point3D()
                        {
                            X = xc,
                            Y = yc,
                            Z = rawSamples.Last().Item3 + currentToolhead.TriggerDistance
                        });

                        BedMappingPoints.Values.First(p => p.X == xc && p.Y == yc).Sample = true;
                    }

                    avgSamples.Add((currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples, source));

                    // Don't shift on last point
                    if (y < numY - 1)
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE, incY, routineXYSpeed);
                    }

                    while (currentToolhead.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }
                }

                var skipLastXMove = numX - x <= 1;

                if (!skipLastXMove)
                {
                    // Move to next X row
                    currentToolhead.X.MoveRelative(Directions.POSITIVE, incX, routineXYSpeed);

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }
                }
            }

            BedMappingResults.Edited = true;

            var results = new StringWriter();

            results.WriteLine("Results:");

            foreach ((var px, var py, var pz, var s) in avgSamples)
            {
                results.WriteLine($"{px:F3},{py:F3},{pz:F3},{s}");
            }

            Logger.WriteDebug(results.ToString());

            if (dumpToCsv)
            {
                Directory.CreateDirectory($@"C:\Essentium\LoggingData\{resultsDir}");
                var logPath = Path.Combine($@"C:\Essentium\LoggingData\{resultsDir}", $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{filenamePrefix}_{numX}x{numY}.csv");

                using (StreamWriter outputFile = new StreamWriter(logPath, true))
                {
                    outputFile.WriteLine("x,y,z,s");

                    foreach ((var px, var py, var pz, var s) in avgSamples)
                    {
                        outputFile.WriteLine($"{px:F3},{py:F3},{pz:F3},{(int)s}");
                    }
                }
            }

            return new Hse.Models.GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = false };
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) OffsetSamplingRoutine(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            var startX = _toolHeads[useToolHead].Settings.CalibrationStartPoints[0];
            var startY = _toolHeads[useToolHead].Settings.CalibrationStartPoints[1];
            var startZ = _toolHeads[useToolHead].Settings.CalibrationStartPoints[2];
            var inc = CalibrationSettings.FlatIncrement;
            var n = CalibrationSettings.FlatNumberOfPoints;
            var minZ = CalibrationSettings.MinZ;
            var buttonDiameter = CalibrationSettings.FlatButtonDiameter;

            return OffsetSamplingRoutine((startX, startY, startZ), inc, n, buttonDiameter, minZ, toolHead);
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor
        /// </summary>
        /// <param name="startCord">triplet tuple for starting point coordinate (center button)</param>
        /// <param name="increment">distance between probes</param>
        /// <param name="n">number of points to probe</param>
        /// <param name="sensorDiameter">temperature to set hozzle to during calibration</param>
        /// <param name="minZ">optional parameter specifying the minimum Z height to probe to</param>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) OffsetSamplingRoutine((double, double, double) startCord, double increment, int n, double buttonDiameter, double minZ = -1, int toolHead = -1)
        {
            #region Setup

            (double startX, double startY, double startZ) = startCord;

            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Move XY to default button center
            Console.WriteLine($"Moving to center of button");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            // Wait for XY move to finish
            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Move Z down to start
            Console.WriteLine($"Moving Z to start position {startZ:F2}");
            CurrentToolHead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (CurrentToolHead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Set current tool head to touch mode
            Console.WriteLine($"Setting tool to TOUCH MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.TOUCH_MODE);

            #endregion Setup

            #region Find Z Grid Probe Start

            CalibrationMinZ = 0; // Prevent Z axis from moving up to far

            // Start calibration touch routine and abort if it has failed
            var touchResult = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(touchResult, "Offset Sampling Routine")) return (-1, -1, -1);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            Console.WriteLine("Done");

            double touchSample = GetCalibrationTouchSample();
            TriggerSourceType touchSource = GetCalibrationTouchSource();  // Opposite tool head trigger is always pressed, so touch source records that. 

            // Find Z probe start position
            double probeStart;

            if (touchSource.HasFlag(TriggerSourceType.SOURCE_CALIBRATION))
            {
                probeStart = Math.Round(touchSample + CalibrationSettings.ProbeDistance, 1);
                Logger.WriteInfo($"Z Probe Start Position = Sample : {touchSample} + ProbeDistance : {CalibrationSettings.ProbeDistance} = {probeStart}");
            }
            else
            {
                Park();
                string location = "Offset Sampling Routine";
                string message = $"Incorrect Start Position: Source: {touchSource}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.AXES_NON_CRITICAL_ERROR, location, message));
                return (-1, -1, -1);
            }

            #endregion Find Z Grid Probe Start

            #region Find XY Calibration Button Center

            Console.WriteLine($"Start XY probing");

            // Update MinZ to avoid angled hozzle contact
            CalibrationMinZ = Math.Round(touchSample - CalibrationSettings.ButtonHeight, 2);

            // X linear probe
            List<(double, double, double, TriggerSourceType)> xResult = GridProbe((startX - buttonDiameter, startY, probeStart), (increment, 0), (n, 1), 1, minZ, toolHead, true, "X").ProbeList;
            if (!_mre.WaitOne(100)) return (-1, -1, -1);

            // Y linear probe
            List<(double, double, double, TriggerSourceType)> yResult = GridProbe((startX, startY - buttonDiameter, probeStart), (0, increment), (1, n), 1, minZ, toolHead, true, "Y").ProbeList;
            if (!_mre.WaitOne(100)) return (-1, -1, -1);

            // Search for edges
            List<(double, double, double, TriggerSourceType)> xButtonProbes = xResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();
            List<(double, double, double, TriggerSourceType)> yButtonProbes = yResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();

            // Verify if button center is located
            double xButtonCenter, yButtonCenter;

            if (xButtonProbes.Count >= 2 && yButtonProbes.Count >= 2)
            {
                double xWidth = xButtonProbes.Select(p => p.Item1).Max() - xButtonProbes.Select(p => p.Item1).Min();
                xButtonCenter = xButtonProbes.Select(p => p.Item1).Min() + xWidth / 2.0;

                double yWidth = yButtonProbes.Select(p => p.Item2).Max() - yButtonProbes.Select(p => p.Item2).Min();
                yButtonCenter = yButtonProbes.Select(p => p.Item2).Min() + yWidth / 2.0;
            }
            else
            {
                Logger.WriteError("Failed to find calibration button edge");
                xButtonCenter = double.NaN;
                yButtonCenter = double.NaN;
            }

            #endregion Find XY Calibration Button Center

            #region Find Z Calibration Probe Start

            // Move Z down to start
            Console.WriteLine($"Moving Z to start position {startZ:F2}");
            CurrentToolHead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (CurrentToolHead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Set current tool head to print mode
            Console.WriteLine($"Setting tool to PRINT MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.PRINT_MODE);

            // Move XY to calibrated button center
            Console.WriteLine($"Moving XY to calibrated button center");
            currentToolhead.X.MoveAbsolute(xButtonCenter, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(yButtonCenter, CalibrationSettings.RoutineXYSpeed);

            // Wait for XY move to finish
            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Start calibration touch routine and abort if it has failed
            var printResult = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(printResult, "Offset Sampling Routine")) return (-1, -1, -1);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            Console.WriteLine("Done");

            double printSample = GetCalibrationTouchSample();
            double zProbeHeight = printSample;
            TriggerSourceType printSource = GetCalibrationTouchSource();

            return (xButtonCenter, yButtonCenter, zProbeHeight);

            #endregion Find Z Calibration Probe Start
        }

        public bool TriggerDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            #region Setup

            _mre.Set();

            // Park before entering
            Park();

            (double startX, double startY, double startZ) = startCord;

            CalibrationMinZ = minZ; // Open up minimal limit on AGenData[524] minZ_Cal during user program StartCalibrationTouchRoutine //Possible issue. Calibration MinZ will be equal to the startZ

            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Heat hozzle to reference temperature
            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");
            currentToolhead.Heater.SetTemp(UserSettings.ToolheadStandbyTemps[currentToolhead.GetId()]);
            currentToolhead.Heater.Enable();

            // Wait for hozzle to heat up
            while (Math.Abs(currentToolhead.Heater.GetTemp() - currentToolhead.Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Disable extruder
            currentToolhead.Extruder.Disable();

            #endregion Setup

            #region XYZ Sensor Touch-up in Print Mode

            // Move Z to safe distance
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Set current tool head to print mode 
            Console.WriteLine($"Set tool to PRINT MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.PRINT_MODE);

            // Move XYZ to start position
            Console.WriteLine($"Moving head to {startX:F2} {startY:F2}");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine($"Moving Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start touch routine and abort if it has failed
            var result = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Trigger Distance Calibration, XYZ Sensor Touch in Print Mode")) return false;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double printModeProbeSample = GetCalibrationTouchSample();
            TriggerSourceType touchModeProbeSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {touchModeProbeSource}");

            #endregion XYZ Sensor Touch-up in Print Mode

            #region XYZ Sensor Touch-up in Touch Mode

            // Move Z to safe distance
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Set current tool head to touch mode 
            Console.WriteLine($"Set tool to TOUCH MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.TOUCH_MODE);

            // Move Z to start position
            Console.WriteLine($"Moving Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start touch routine and abort if it has failed
            result = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Trigger Distance Calibration, XYZ Sensor Touch in Touch Mode")) return false;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double touchModeProbeSample = GetCalibrationTouchSample();
            TriggerSourceType printModeProbeSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {printModeProbeSource}");

            #endregion XYZ Sensor Touch-up in Touch Mode

            #region XYZ Sensor Touch-up in Touch Mode W/ Flag Raised

            // Move Z to safe distance
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start flag lift routine
            Console.WriteLine($"Starting Flag Lift Routine");
            SwapAxis.SwapToolHeadList[toolHead].LiftFlag();

            // Abort and error out if flag raise routine has timed out
            if (!SpinWait.SpinUntil(() => !SwapAxis.SwapToolHeadList[toolHead].MonitorFlagLift, 8000))
            {
                SwapAxis.SwapToolHeadList[toolHead].StartFlagLift = false;
                SwapAxis.SwapToolHeadList[toolHead].FlagLifted = false; // Reset flag state
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            // Move Z to start position
            Console.WriteLine($"Moving Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start touch routine and abort if it has failed
            result = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Trigger Distance Calibration, XYZ Sensor Touch W/ Flag Lifted in Touch Mode")) return false;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            // Move Z to safe distance
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Set current tool head to touch mode
            Console.WriteLine($"Set tool to TOUCH MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.TOUCH_MODE);
            SwapAxis.SwapToolHeadList[toolHead].FlagLifted = false; // Reset flag state

            // Verify active touch sensor state
            if (SwapAxis.SwapToolHeadList[toolHead].TouchSensor.GetState().ToLogicalState())
            {
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            double touchModeFlagUpProbeSample = GetCalibrationTouchSample();
            TriggerSourceType touchModeFlagUpProbeSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {touchModeFlagUpProbeSource}");

            #endregion XYZ Sensor Touch-up in Touch Mode W/ Flag Raised

            #region Trigger Distance Calculation

            double toolOffset = printModeProbeSample - touchModeProbeSample;
            double triggerDistance = touchModeProbeSample - touchModeFlagUpProbeSample;

            SaveToolOffset(toolHead, toolOffset);
            SaveTriggerDistance(toolHead, triggerDistance);
            Console.WriteLine($"Trigger Distance Calibration Done: {touchModeProbeSample:F3} - {touchModeFlagUpProbeSample:F3} = {triggerDistance:F3}");
            return true;

            #endregion Trigger Distance Calculation
        }

        public double LockDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            _mre.Set();

            (double startX, double startY, double startZ) = startCord;

            CalibrationMinZ = startZ + minZ;

            var currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Set current tool head to print mode. 
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.PRINT_MODE);

            // Move Z to safe distance
            Console.WriteLine($"Moving Z Down by {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveRelative(Directions.POSITIVE, CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // Park
            Console.WriteLine("Parking Heads");
            CurrentToolHead.X.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
            CurrentToolHead.Y.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

            // Wait for park move to finish
            while (_toolHeads.Any(t => t.IsInMotion))
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // heat hozzle to reference temp to account for thermal expansion
            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");
            currentToolhead.Heater.SetTemp(UserSettings.ToolheadStandbyTemps[currentToolhead.GetId()]);
            currentToolhead.Heater.Enable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(currentToolhead.Heater.GetTemp() - currentToolhead.Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            currentToolhead.Extruder.Disable();

            // Move tool to center of button
            Console.WriteLine($"Moving head to start {startX:F2} {startY:F2}");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            // Wait for move to finish
            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // Move Z down
            Console.WriteLine($"Moving Z to start {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // Start touch routine and abort if it has failed
            var result = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Lock Distance Calibration"))
                return double.NaN;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double printModeSample = GetCalibrationTouchSample();
            TriggerSourceType source_PrintMode = GetCalibrationTouchSource();

            _currentToolhead.TriggerDistance = 0;

            Console.WriteLine($"Moving Z to start {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // Set current tool head to touch mode. 
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.TOUCH_MODE);

            // Start touch routine and abort if it has failed
            Logger.WriteInfo("Starting ZPrime Probe");
            result = StartTouchRoutine(toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Lock Distance Calibration"))
                return double.NaN;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double touchModeSample = GetCalibrationTouchSample();
            TriggerSourceType source_TouchMode = GetCalibrationTouchSource();

            SetDefaultLimits();

            Console.WriteLine($"Moving Z to start {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // Move Z to safe distance
            Console.WriteLine($"Moving Z Down by {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveRelative(Directions.POSITIVE, CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Parking Heads");
            CurrentToolHead.X.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
            CurrentToolHead.Y.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

            while (_toolHeads.Any(t => t.IsInMotion))
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            double lockOffset = printModeSample - touchModeSample;
            Console.WriteLine($"Lock Distance Calibration Done: {printModeSample:F3} - {touchModeSample:F3} = {lockOffset:F3} TouchMode Source: {Enum.GetName(typeof(TriggerSourceType), source_TouchMode)} PrintMode Source: {Enum.GetName(typeof(TriggerSourceType), source_PrintMode)}");

            return lockOffset;
        }

        public bool TriggerDistanceCalibration(int toolHead = -1)
        {
            var _toolHead = toolHead;

            if (_toolHead < 0)
                _toolHead = _currentToolhead.ID == ToolHeadId.T0 ? 0 : 1;

            var startX = _toolHeads[toolHead].Settings.CalibrationStartPoints[0];
            var startY = _toolHeads[toolHead].Settings.CalibrationStartPoints[1];
            var startZ = _toolHeads[toolHead].Settings.CalibrationStartPoints[2];

            return TriggerDistanceCalibration((startX, startY, startZ), CalibrationSettings.MinZ, _toolHead);
        }

        public double LockDistanceCalibration(int toolHead = -1)
        {
            var _toolHead = toolHead;

            if (_toolHead < 0)
                _toolHead = _currentToolhead.ID == ToolHeadId.T0 ? 0 : 1;

            var startX = _toolHeads[toolHead].Settings.CalibrationStartPoints[0];
            var startY = _toolHeads[toolHead].Settings.CalibrationStartPoints[1];
            var startZ = _toolHeads[toolHead].Settings.CalibrationStartPoints[2];

            return LockDistanceCalibration((startX, startY, startZ), CalibrationSettings.MinZ, _toolHead);
        }

        public void SaveOffsets((double, double, double) offsets)
        {
            var file = $"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}";
            var settings = ToolheadT1Settings.Load(file);

            settings.Offsets = new double[] { offsets.Item1, offsets.Item2, offsets.Item3, settings.Offsets[3] };
            settings.Save();
        }

        public override void StartCNC()
        {
            SwapToolhead(_currentToolhead.ID, SwapToolheadMode.PRINT_MODE);

            IsPrintPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, _toolHeads, CncSettings, BedSettings, Codes);


            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            FillBuffer(CncSettings.ComputerBufferSize);
            Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");

            _toolHeads.ForEach(t => (t.Extruder as Axis).RptWait = SwapAxis.DitherWait);

            Controller101.CNCA.Start();
        }

        public bool ValidateCanistersReadyToPrint(List<int> involvedToolheads)
        {
            bool allOk = true;
            foreach (var th in involvedToolheads)
            {
                for (int i = 0; i < 2; i++)  // 2 canisters per toolhead
                {
                    if (SmartFeeder.GetState(th * 2 + i) == CanisterState.Loaded)
                        SmartFeeder.StartAutoFeed(th * 2 + i);
                }

                allOk &= SmartFeeder.GetState(th * 2) == CanisterState.AutoMode || SmartFeeder.GetState(th * 2 + 1) == CanisterState.AutoMode;
            }

            return allOk;

        }

        public void StopCNC()
        {
            base.StopCNC();

        }
        public void CloseStream()
        {
            _gcodeSegmentStreamer.Close();
        }
        public void AbortCNC()
        {
            
            Controller101.CNCA.Abort();
        }

        public override void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPrintPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            Controller101.CNCA.Start();

            foreach (AgitoToolheadBase t in _toolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public void ReloadOffsets()
        {
            var settings = ToolheadT1Settings.Load($"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}");

            _toolHeads[1].Offsets = settings.Offsets;
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t.Heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.GetId()), 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        public void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (AgitoToolhead t in _toolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(GetHeaterSetPoint((int)t.ID));
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z0.Position} H{GetHeaterSetPoint((int)t.ID)}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }

        public override void Disconnect()
        {
            Disconnect(true);

            base.Disconnect();
        }

        public override void StopStatusMonitor()
        {
            Disconnect(false);

            base.StopStatusMonitor();
        }

        public override dynamic GetStatus()
        {
            var statusToolHead = ToolHeadStatusList[ActiveToolHeadId] as IHSEToolStatus;
            var statusCNC = CNCStatus;

            // start stopwatch on first poll
            if (!trendStopWatch.IsRunning)
            {
                trendStopWatch.Start();
            }

            var ts = trendStopWatch.ElapsedTicks;
            var prtinterStatus = new PrinterStatus()
            {
                lightOnOff = false,
                AbIndex = 0,
                AblTouchSensor = statusToolHead.TouchSensor.Value,//SwapAxisStatus.TouchSensors[ActiveToolHeadId].Value,
                ActiveAblDone = false, // TODO: need to pull out abl completion via z offsets or flag
                ActiveTouchDone = true, // TODO: so we don't have to wait, needs to be implemented as it's own method or state
                AutoBedLevelIterations = null,
                AutoBedLevelPoints = null,
                Axe1Warnings = 0,
                Axe2Warnings = 0,
                Axe3Warnings = 0,
                Axe4Warnings = 0,
                Axe5Warnings = 0,
                Axe6Warnings = 0,
                Axe7Warnings = 0,
                AxeEStatus = 0,
                AxeHStatus = 0,
                AxeXStatus = 0,
                AxeYStatus = 0,
                AxeZ1Status = 0,
                AxeZ2Status = 0,
                AxeZ3Status = 0,
                BedPlanarizationPoints = null,
                BedPlanarizationResult = null,
                BedRequest = false,
                BedTarget = 0,
                BlPointsFn = "",
                CoolDownTime = 6, // S model cooldown
                //DecayHeight = 0,
                DemandPathVelocity = 0,
                DoorPolarity = false,
                //ElapsedPrintingTime = 0,
                Enable = false, // should likely get filled by state machine
                EnableTopo = false,
                Error = new ErrorInformation(), // no errors
                FanDuty = statusToolHead.PartFanDuty.Value,
                //FirstLayerOffset = 0,
                Hozzle = statusToolHead.HEnable.Value == ON_OFF.ON,
                //HozzleCTE = 0,
                HozzleCte = 0,
                HozzleTargetTemperature = statusToolHead.HTargetTemperature.Value,
                HozzleTemperature = statusToolHead.HTemperature.Value,
                HozzleTemperatureRef = statusToolHead.HTargetTemperature.Value,
                InPhaseX = true, // we aren't out of phase
                IOBoardStatus = null,
                Ir1Request = false,
                Ir1Target = 0,
                Ir2Request = false,
                Ir2Target = 0,
                IR2Valid = false,
                JogDistanceE = EDistance,
                JogDistanceXY = XYDistance,
                JogDistanceZ = ZDistance,
                JogMaxVelocityE = 250, // TODO: load from config
                JogMaxVelocityXY = 100, // TODO: load from config
                JogMaxVelocityZ = 100, // TODO: load from config
                JogVelocityE = ESpeed,
                JogVelocityXY = XYSpeed,
                JogVelocityZ = ZSpeed,
                MidasVersion = "Agito",
                Model = ModelLibrary.Printer.Enums.ModelsEnum.HT,
                OffSet = _currentToolhead.TriggerDistance,
                Override = FeedrateOverride,
                PartFan = statusToolHead.PartFanEnable.Value == ON_OFF.ON,
                Pause = IsPrintPaused,
                PositionE = statusToolHead.PositionE.Value,
                PositionLimits = new List<LimitValues>(new LimitValues[] {
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.X,
                        MaxMeasuredValue = _currentToolhead.X.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.X.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.X.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.X.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Y,
                        MaxMeasuredValue = _currentToolhead.Y.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.Y.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.Y.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.Y.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Z,
                        MaxMeasuredValue = _currentToolhead.Z.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.Z.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.Z.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.Z.MinPositionLimit
                    }
                }),

                PositionX = statusToolHead.PositionX.Value,
                PositionY = statusToolHead.PositionY.Value,
                PositionZ1 = statusToolHead.PositionZ.Value,
                PrinterParameters = new ParametersConfiguration() // possibly fill this in from IProcess
                {
                    ExtrucionCompensation = 1,
                    LayerCorrectionAmount = 0,
                    ParkPositionE = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.E],
                    ParkPositionX = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                    ParkPositionY = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                    ParkPositionZ = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z],
                    StandByTempetureBed = 60,
                    StandByTempetureH1 = UserSettings.ToolheadStandbyTemps[ActiveToolHeadId],
                    StandByTempetureIR1 = 20,
                    StandByTempetureIR2 = 20,
                    UtilityPositionX = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.X],
                    UtilityPositionY = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Y],
                    UtilityPositionZ = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Z]
                },
                PrintFile = "",
                ProbeDistance = 0,
                Progress = 0,
                SafetyDoor = false, // ?
                SpeedMode = false, // ?
                Status = 0,
                SubStatus = 0, // also needs to be set in process, may not be applicable
                TrendCurrentExtruder = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.ECurrent.Value },
                TrendCurrentHozzle = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HCurrent.Value },
                TrendHozzleSetTemperature = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HTargetTemperature.Value },
                TrendHozzleTemperature = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HTemperature.Value },
                TrendPositionZ = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.PositionZ.Value },
                TrendVelocity = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelZ.Value },
                TrendVelocityE = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelE.Value },
                TrendVelocityX = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelX.Value },
                TrendVelocityY = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelY.Value },
                VacuumError = false,
                VacuumOnOff = false,
                Warnings = false,
                ZHomeLearnedDone = true // Not sure if agito needs this anymore with the new bed level
            };

            return prtinterStatus;
        }

        /// <summary>
        /// Download parameters to controllers and peripherals
        /// </summary>
        /// <returns></returns>
        public override bool DownloadConfigurations()
        {
            base.DownloadConfigurations();
            SetSwapAxisParameters();
            SetSmartFeederParameters();
            SetVacuumBedParameters();

            return true;
        }

        private void SetVacuumBedParameters()
        {
            VacuumBedPWMSettings config;
            try
            {
                config = VacuumBedPWMSettings.Load($"{_featuresPath}{FileNames.VACUUM_BED_PARAMS}").Save();
            }
            catch (Exception ex)
            {
                throw new Exception("Vacuum Bed Parameters loading error", ex);
            }

            _vacuumBed.Frequency = config.Frequency;
        }

        private void SetSmartFeederParameters()
        {
            SmartFeederSettings config;
            try
            {
                config = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}").Save();
            }
            catch (Exception ex)
            {
                throw new Exception("Smart Feeder Parameters loading error", ex);
            }

            if(SmartFeeder is ITorqueControl)
            {
                (SmartFeeder as ITorqueControl).AntiWindupThreashold = config.AntiWindupThreashold;
                (SmartFeeder as ITorqueControl).Ki = config.Ki;
                (SmartFeeder as ITorqueControl).MaxIntegral = config.MaxIntegral;
                (SmartFeeder as ITorqueControl).TorqueSetPoint = config.TorqueSetPoint;
                (SmartFeeder as ITorqueControl).EnableDataLogger = config.EnableTorqueDataLog;
            }
            SmartFeeder.FeedSpeed = config.FeedSpeed;
            SmartFeeder.PulsesPerMM_Denominator = config.PulsesPerMM_Denominator;
            SmartFeeder.PulsesPerMM_Numerator = config.PulsesPerMM_Numerator;
            SmartFeeder.TorqueThreshold = config.TorqueThreshold;


        }

        public void SetSwapAxisParameters()
        {
            SwapSettings _swapSettings;
            try
            {
                _swapSettings = SwapSettings.Load($"{_featuresPath}{FileNames.SWAP_PARAMS}").Backup().Save();
            }
            catch (Exception ex)
            {
                throw new Exception("Swap Parameters loading error", ex);
            }

            // Set the swap axis registers from configs: TODO: Move this somehwhere more legit. 
            for (int i = 0; i < SwapAxis.SwapToolHeadList.Count; i++)
            {
                SwapAxis.SwapToolHeadList[i].PreloadAngle = _swapSettings.PreloadSteps[i];
                SwapAxis.SwapToolHeadList[i].PrintAngle = _swapSettings.PrintSteps[i];
                SwapAxis.SwapToolHeadList[i].JamRecoverDistance = _swapSettings.JamRecoverDistance[i];
            }

            SwapAxis.SwapSpeed = _swapSettings.SwapSpeed;
            SwapAxis.DitherRate = _swapSettings.DitherRate;
            SwapAxis.DitherAmplitude = _swapSettings.DitherAmplitude;
            SwapAxis.DitherWait = _swapSettings.DitherWait;
            SwapAxis.SwapMaxTries = _swapSettings.SwapMaxTries;
            SwapAxis.FastHome = _swapSettings.FastHome;
            SwapAxis.SlowHome = _swapSettings.SlowHome;
            SwapAxis.BacklashCompensation = _swapSettings.BacklashCompensation;
            SwapAxis.JamRecoverSpeed = _swapSettings.JamRecoverSpeed;
            SwapAxis.SlowFlagLift = _swapSettings.SlowFlagLift;
        }

        public void SwapToolhead(ToolHeadId toolHeadID, SwapToolheadMode mode)
        {
            int currentTool = SwapAxis.ActiveHead;
            Logger.WriteDebug($"Changing toolhead from {currentTool} to {toolHeadID}, {mode}");

            switch (mode)
            {
                case SwapToolheadMode.PRINT_MODE:
                    SwapAxis.SwapToolHeadList[(int)toolHeadID].SetPrintMode();
                    SwapAxis.ActiveHead = (int)toolHeadID; // do we need this? Yes this writes to the user program and is used there.
                    break;
                case SwapToolheadMode.TOUCH_MODE:
                    SwapAxis.SwapToolHeadList[(int)toolHeadID].SetTouchMode();
                    SwapAxis.ActiveHead = (int)toolHeadID;
                    break;
                default:
                    break;
            }
            ActiveToolHeadId = (int)toolHeadID;
            while (ToolHeadToggling)
            {
                Thread.Sleep(1000);
                Logger.WriteDebug("Waiting for swap to finish.");
            }
            CurrentToolHead.Extruder.Stop();

            Logger.WriteDebug("Tool Swap Complete!");
        }

        public override bool HomeAll()
        {

            TopoEnable = TopoState.Disabled;
            Z0.Home();

            zWasManuallyZeroed = false;
            Thread.Sleep(BedSettings.HomeWait);

            foreach (var axis in MainAxes)
            {
                if (axis == Z0)
                    continue;

                axis.Home();
            }

            Logger.WriteDebug("Waiting for homing to stop");
            while (ToolHeads[0].IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                {
                    Logger.WriteError("In Homing: Cancelled XY Homing");
                    return false;
                }
                Thread.Sleep(500);
            }
            if (!ToolHeads[0].IsHomeSuccessful)
            {
                Logger.WriteError("In Homing: Homing Sequence was not successful!");
                return false;
            }

            SetHomePositions(); //Home and SetOffsets

            EnableAll();
            ToolHeads.ForEach(t => t.Heater.Disable());

            Logger.WriteDebug("Home Successful");
            return IsHomeSuccessful;
        }

        public override void SetHomePositions()
        {
            //Reload MachineParameters in case ABL was performed already
            ReloadBedParameters();

            //Set Limits
            SetDefaultLimits();

            var th = ToolHeads[0];
            th.X.SetPosition(th.X.HomePosition);
            th.Y.SetPosition(th.Y.HomePosition);
            th.Z.SetPosition(th.Z.HomePosition);

        }

        public void Jog(AxisId id, JogType jogType, Directions direction)
        {
            var axis = GetAxisByAxisId(id);
            double distance, speed;

            switch (id)
            {
                case AxisId.X0:
                case AxisId.Y0:
                case AxisId.X1:
                case AxisId.Y1:
                    distance = XYDistance;
                    speed = XYSpeed;
                    break;

                case AxisId.E0:
                case AxisId.E1:
                    distance = EDistance;
                    speed = ESpeed;
                    break;

                case AxisId.Z1:
                    distance = ZDistance;
                    speed = ZSpeed;
                    break;

                default:
                    distance = 0;
                    speed = 0;
                    break;
            }

            switch (jogType)
            {
                case JogType.DISTANCE:
                    axis.MoveRelative(direction, distance, speed);
                    break;

                case JogType.VELOCITY:
                    axis.JogVelocity(direction, speed);
                    break;

                default:
                    break;
            }
        }

        public string ReportExtruderRegisters(int extruderId = 0)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"UserMode: {Extruders[extruderId].UserMode} | ");
            sb.Append($"IsInMotion: {Extruders[extruderId].IsInMotion} | ");
            sb.Append($"MotionMode: {Extruders[extruderId].MotionMode} | ");
            sb.Append($"Sync_Enabled: {Controller101.GetRegister<int>(Extruders[extruderId].CncSynchronizationEnabled.ToString())} | ");
            sb.Append($"Ratio: {Controller101.GetRegister<int>(Extruders[extruderId].CncRatio.ToString())} | ");
            sb.Append($"kValue: {Controller101.GetRegister<int>(Extruders[extruderId].CncKValue.ToString())} | ");
            sb.Append($"Speed: {Extruders[extruderId].Velocity} |");
            sb.Append($"prevCNCVel: {Controller101.GetRegister<int>(Registers240.Controller101.PREVIOUS_CNC_VELOCITY_E0)}");
            return sb.ToString();
        }

        public override void StartDataLogging()
        {
            // NOTE: ANY CHANGE ON LOG FILE FORMAT PLEASE CHANGE VERSION
            ConfigureLogger(Controller101);
            Controller101.DataLogger.LogFileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm")}_{Path.GetFileNameWithoutExtension(FileName)}_101.txt";
            Controller101.DataLogger.LogFilePath = LogDataFilePath;
            List<string> columnNames = new List<string> { "TimeStamp[sec]", "Samples",
                "X_PosRef", "X_Pos", "X_VelRef", "X_Vel", "X_Current",
                "Y_PosRef", "Y_Pos", "Y_VelRef", "Y_Vel", "Y_Current",
                "Z_PosRef", "Z_Pos", "Z_VelRef", "Z_Vel", "Z_Current",
                "E_PosRef", "E_Pos", "E_VelRef", "E_Vel", "E_Current",
                "H0_TempRef", "H0_Temp", "T0_PartFanDuty", "T0_PartFanEnable", "H0_Current",
                "H1_TempRef", "H1_Temp", "T1_PartFanDuty", "T1_PartFanEnable", "H1_Current",
                "Swap_PosRef", "Swap_Pos", "Swap_VelRef", "Swap_Vel", "Swap_Current",
                "CNC_SegmentID", "ActiveHead"};

            LoggerHeader loggerHeader = new LoggerHeader
            {
                Version = new Version("1.0.1"),  // <---- CHANGE HERE 
                ProductModel = "HSE 240",
                ColumnNames = columnNames,
                Description = $"This file contains Axis data of: X, Y, Z, E H0/1, CNC Segment ID, ActiveToolHead\n" +
                $"Convertions: X=[{X0.ConvertToCounts(1)} counts/mm], Y=[{Y0.ConvertToCounts(1)} counts/mm], Z=[{Z0.ConvertToCounts(1)} counts/mm], E=[{E0.ConvertToCounts(1)} counts/mm]",
                FileName = FileName,
                MachineID = "000",
            };
            Controller101.DataLogger.StartUploadTimer(loggerHeader);

        }

        public override void StopDataLogging()
        {
            Controller101.DataLogger.StopUploadTimer();
        }

        #region SmartFeeder


        private void SmartFeeder_FilamentRunout(object sender, int canister)
        {
            RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.FILAMENT_RUNOUT, $"CANISTER_{canister}", $"Filament Runout on Canister {canister}"));
        }

        public void JogDexExtruder(double velocity, Directions direction)
        {
            //CurrentToolHead.Extruder.SetPosition(0);
            switch (direction)
            {
                case Directions.POSITIVE:
                    if (ActiveToolHeadId == 1)
                        CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, velocity);
                    if (ActiveToolHeadId == 0)
                        CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, velocity);
                    break;
                case Directions.NEGATIVE:
                    if (ActiveToolHeadId == 1)
                        CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, velocity);
                    if (ActiveToolHeadId == 0)
                        CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, velocity);
                    break;
            }


        }

        public void MoveDexExtruder(double velocity, Directions direction, double Length)
        {
            //CurrentToolHead.Extruder.SetPosition(0);
            switch (direction)
            {
                case Directions.POSITIVE:
                    if (ActiveToolHeadId == 1)
                        CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, Length, velocity);
                    if (ActiveToolHeadId == 0)
                        CurrentToolHead.Extruder.MoveRelative(Directions.POSITIVE, Length, velocity);
                    break;
                case Directions.NEGATIVE:
                    if (ActiveToolHeadId == 1)
                        CurrentToolHead.Extruder.MoveRelative(Directions.POSITIVE, Length, velocity);
                    if (ActiveToolHeadId == 0)
                        CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, Length, velocity);
                    break;
            }


        }

        /// <summary>
        /// Finds which canister ran out. Waits for print motion 
        /// to stop and then starts swap.
        /// </summary>
        /// <param name="runOutSensorReleased"></param>
        /// <returns></returns>
        public bool InPrintSwap(int canisterNum)
        {
            _mre.Set();

            return false;
            /*
            Feeder canRunout;
            if (runOutSensorReleased == "LSR_0")
                canRunout = Feeder.ONE;
            else if (runOutSensorReleased == "LSR_1")
                canRunout = Feeder.TWO;
            else if (runOutSensorReleased == "LSR_2")
                canRunout = Feeder.THREE;
            else if (runOutSensorReleased == "LSR_3")
                canRunout = Feeder.FOUR;
            else
            {
                Logger.WriteError("Invalid canister read from clear core.");
                return false;
            }
            Console.WriteLine("At 1");
            while (CurrentToolHead.IsInMotion)
            {
                Console.WriteLine("In motion: " + CurrentToolHead.IsInMotion);
                if (!_mre.WaitOne(100))
                    return false;
            }
            Console.WriteLine("At 2");
            bool isSwapSuccessful = CanisterSwap(canRunout);
            // Add wipe
            Console.WriteLine("At 6");

            return isSwapSuccessful;
            */
        }

        public override bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length)
        {
            int i = 0;
            Logger.WriteInfo($"Unload T{toolheadId}, {tempRef}, {speed}, {length}");
            int timeout = 30000;
            int threashold = 5;
            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;


            ToolHeads[toolheadId].Heater.SetTemp(tempRef);
            ToolHeads[toolheadId].Heater.Enable();
            var task = Task.Run(() =>
            {
                while (ToolHeads[toolheadId].Heater.GetTemp() <= (tempRef - threashold))
                {
                    if (ct.IsCancellationRequested)
                        break;
                    i = (i + 1) % 5;
                    if (i == 0)
                    {
                        Logger.WriteInfo($" {ToolHeads[toolheadId].Heater.GetTemp()} <= {tempRef + threashold}, {ToolHeads[toolheadId].Heater.GetTemp() <= (tempRef - threashold)}");
                    }
                    Task.Delay(1000).Wait();

                };
                Logger.WriteInfo($"Temp Ok");
            }, ct);

            if (!task.Wait(TimeSpan.FromMilliseconds(timeout)))
            {
                ToolHeads[toolheadId].Heater.Disable();
                Logger.WriteError($"Thermal-runaway detected on UnLoad Routine: TempRef={tempRef}, Temp={ToolHeads[toolheadId].Heater.GetTemp()}, Timeout={(double)timeout / 1000}");
                string location = "Unload Routine";
                string message = $"Thermal - runaway detected on Unload Routine";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.THERMAL_RUNAWAY, location, message));
                tokenSource2.Cancel();
                return false;
            }

            Logger.WriteInfo("Starting Extruder Unload");
            MoveDexExtruder(speed, Directions.NEGATIVE, length);

            Logger.WriteInfo("Unloading...");
            task = Task.Run(() =>
            {
                while (ToolHeads[toolheadId].Extruder.IsInMotion)
                {
                    if (ct.IsCancellationRequested)
                        break;
                    Task.Delay(500).Wait();

                };
                Logger.WriteError($"Extruder {toolheadId} motion ended: {(ToolHeads[toolheadId].Extruder as Axis).MotionReason}");
            }, ct);


            if (!task.Wait(TimeSpan.FromMilliseconds(1500 * Math.Abs(length) / Math.Abs(speed))))
            {
                ToolHeads[toolheadId].Heater.Disable();
                Logger.WriteError($"Extruder didn't finish move correctly on Unload Routine");
                tokenSource2.Cancel();
                return false;
            }

            Logger.WriteInfo("Disabling Heater");
            ToolHeads[toolheadId].Heater.Disable();
            return true;
        }

        /// <summary>
        /// Initialize Routine to update canister state
        /// </summary>
        public void InitializeCanisters()
        {
            for (int i = 0; i < SmartFeeder.NumberOfCanisters; i++)
            {
                SmartFeeder.Jog(i, 10);
                Thread.Sleep(200);
                SmartFeeder.Stop(i);
            }
            Recover();
        }

        public override bool LoadToolhead(int toolheadId, double tempRef, double speed, double length)
        {
            int i = 0;
            Logger.WriteInfo($"Load T{toolheadId}, {tempRef}, {speed}, {length}");
            int timeout = 30000;
            int threashold = 5;
            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;


            ToolHeads[toolheadId].Heater.SetTemp(tempRef);
            ToolHeads[toolheadId].Heater.Enable();
            var task = Task.Run(() =>
            {
                while (ToolHeads[toolheadId].Heater.GetTemp() <= (tempRef - threashold))
                {
                    if (ct.IsCancellationRequested)
                        break;
                    i = (i + 1) % 5;
                    if (i == 0)
                    {
                        Logger.WriteInfo($" {ToolHeads[toolheadId].Heater.GetTemp()} <= {tempRef + threashold}, {ToolHeads[toolheadId].Heater.GetTemp() <= (tempRef - threashold)}");
                    }
                    Task.Delay(1000).Wait();

                };
                Logger.WriteInfo($"Temp Ok");
            }, ct);

            if (!task.Wait(TimeSpan.FromMilliseconds(timeout)))
            {
                ToolHeads[toolheadId].Heater.Disable();
                Logger.WriteError($"Thermal-runaway detected on Load Routine: TempRef={tempRef}, Temp={ToolHeads[toolheadId].Heater.GetTemp()}, Timeout={(double)timeout / 1000}");
                string location = "load Routine";
                string message = $"Thermal - runaway detected on Unload Routine";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.THERMAL_RUNAWAY, location, message));
                tokenSource2.Cancel();
                return false;
            }

            Logger.WriteInfo("Starting Extruder load");

            MoveDexExtruder(speed, Directions.POSITIVE, length);


            Logger.WriteInfo("loading...");
            task = Task.Run(() =>
            {
                while (ToolHeads[toolheadId].Extruder.IsInMotion)
                {
                    if (ct.IsCancellationRequested)
                        break;
                    Task.Delay(500).Wait();

                };
                Logger.WriteError($"Extruder {toolheadId} motion ended: {(ToolHeads[toolheadId].Extruder as Axis).MotionReason}");
            }, ct);


            if (!task.Wait(TimeSpan.FromMilliseconds(1500 * Math.Abs(length) / Math.Abs(speed))))
            {
                ToolHeads[toolheadId].Heater.Disable();
                Logger.WriteError($"Extruder didn't finish move correctly on Unload Routine");
                tokenSource2.Cancel();
                return false;
            }

            Logger.WriteInfo("Disabling Heater");
            ToolHeads[toolheadId].Heater.Disable();
            return true;
        }

        public bool CanisterSwap(int toolheadId)
        {
            throw new NotImplementedException();
            /*
            Feeder activeCanister;
            if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.ONE] == FeederState.PrintReady)
                activeCanister = Feeder.ONE;
            else if (_product.AutoFilamentFeederSettings.FeederStates[(int)Feeder.TWO] == FeederState.PrintReady)
                activeCanister = Feeder.TWO;
            else
            {
                Logger.WriteError("No loaded filament in T0 head.");
                return;
            }

            
            Feeder loadFeeder;
            string loadingMaterial;
            string unLoadingMaterial;
            if (activeCanBeforeSwap == Feeder.ONE)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.TWO] == FeederState.Preloaded)
                {
                    loadFeeder = Feeder.TWO;
                    unLoadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.ONE];
                    loadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.TWO];
                }
                else
                {
                    Logger.WriteError("The canister to load from is not in the preload state");
                    return false;
                }
            }
            else if (activeCanBeforeSwap == Feeder.TWO)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.ONE] == FeederState.Preloaded)
                {
                    loadFeeder = Feeder.ONE;
                    unLoadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.TWO];
                    loadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.ONE];
                }
                else
                {
                    Logger.WriteError("The canister to load from is not in the preload state");
                    return false;
                }
            }
            else if (activeCanBeforeSwap == Feeder.THREE)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.FOUR] == FeederState.Preloaded)
                {
                    loadFeeder = Feeder.FOUR;
                    unLoadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.THREE];
                    loadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.FOUR];
                }
                else
                {
                    Logger.WriteError("The canister to load from is not in the preload state");
                    return false;
                }
            }
            else if (activeCanBeforeSwap == Feeder.FOUR)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.THREE] == FeederState.Preloaded)
                {
                    loadFeeder = Feeder.THREE;
                    unLoadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.FOUR];
                    loadingMaterial = AutoFilamentFeederSettings.FeederMaterials[(int)Feeder.THREE];
                }
                else
                {
                    Logger.WriteError("The canister to load from is not in the preload state");
                    return false;
                }
            }
            else
            {
                Logger.WriteError("Invalid canister passed into to swap filament function.");
                return false;
            }

            bool isCanUnloaded = CanisterUnload(activeCanBeforeSwap, loadingMaterial);
            if (isCanUnloaded)
            {
                bool isCanLoaded = CanisterLoad(loadFeeder, unLoadingMaterial);
                if (isCanLoaded)
                    return true;
            }
            else
            {
                Logger.WriteError("Swap Aborted. Unload was not succesful.");
                return false;
            }
            return false;
            */
        }

        public bool RunRecover { get; set; } = false;

        public void FireCancellationToken(object sender, int canister)
        {
            RunRecover = true;
            //ctSourceCanister[canister]?.Cancel();
        }

        /*----- Code Mod for Testing-----*/

        //public event EventHandler<int> RecoveryRequested;

        //protected virtual void OnRecoveryRequested(int canister)
        //{
        //    RecoveryRequested?.Invoke(this, canister);
        //}

        //public void CanisterRecover(object sender, int canister)
        //{
        //    Thread.Sleep(400); // This delay is needed and 400 ms seems to be the samllest value that works

        //    SmartFeeder.InRecovery = true;
        //    SmartFeeder.Jog(canister, -1 * SmartFeeder.RecoverySpeed);

        //    while (SmartFeeder.Torques[canister] >= SmartFeeder.TorqueThreshold) Thread.Sleep(100);
        //    SmartFeeder.Stop(canister);

        //    Logger.WriteDebug($"Canister {canister} Load Re-try Initiated");

        //    SmartFeeder.RecoveryCount[canister]++;
        //    SmartFeeder.InRecovery = false;
        //}

        /*-----Code Mod for Testing-----*/

        /// <summary>
        /// Returns true if Load was successful
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        public bool CanisterLoad(int canisterNum)
        {
            SmartFeeder.TorqueErrorDetected += FireCancellationToken;


            //// For testing
            //RecoveryRequested += CanisterRecover; 


            var config = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}").Save();
            //int thID = GetToolheadFromCanister(canisterNum); // Currently not used in CanisterLoad
            SmartFeeder.RecoveryCount[canisterNum] = 0;
            SmartFeeder.InRecovery = false;

            while (SmartFeeder.RecoveryCount[canisterNum] < SmartFeeder.RecoveryMax & GetCanisterState(canisterNum) != CanisterState.Loaded)
            {
                // Initiate new instance of cancellation token in each loop cycle
                ctSourceCanister[canisterNum] = new CancellationTokenSource();
                var ct = ctSourceCanister[canisterNum].Token;

                // Try to Load canister
                if (!SmartFeeder.Load(canisterNum, CanisterJogSpeed))
                {
                    var error = CanisterGenericError(canisterNum, "Canister could not Load");
                    Logger.WriteError(error);
                    return false;
                }

                // Wait for canister to load
                var task = Task.Run(async () =>
                {
                    ct.ThrowIfCancellationRequested();
                    while (GetCanisterState(canisterNum) != CanisterState.Loaded)
                    {
                        if (RunRecover)
                        {
                            SmartFeeder.InRecovery = true;

                            RunRecover = false;

                            Thread.Sleep(400); // This delay is needed and 400 ms seems to be the samllest value that works
                            
                            SmartFeeder.Jog(canisterNum, -1 * SmartFeeder.RecoverySpeed);

                            while (SmartFeeder.Torques[canisterNum] >= SmartFeeder.TorqueThreshold) Thread.Sleep(100);
                            SmartFeeder.Stop(canisterNum);

                            Logger.WriteDebug($"Canister {canisterNum} Load Re-try Initiated");

                            SmartFeeder.RecoveryCount[canisterNum]++;
                            
                            SmartFeeder.InRecovery = false;

                            break;
                        }

                        if (ct.IsCancellationRequested)
                        {
                            ct.ThrowIfCancellationRequested();


                            //// For testing
                            //OnRecoveryRequested(canisterNum); 


                            Logger.WriteDebug("Canister Load Cancelled");
                            break;
                        }
                        await Task.Delay(500);
                    }
                }, ct);/*.ContinueWith((t) =>
                {
                    Thread.Sleep(400); // This delay is needed and 400 ms seems to be the samllest value that works

                    SmartFeeder.InRecovery = true;
                    SmartFeeder.Jog(canisterNum, -1 * SmartFeeder.RecoverySpeed);

                    while (SmartFeeder.Torques[canisterNum] >= SmartFeeder.TorqueThreshold) Thread.Sleep(100);
                    SmartFeeder.Stop(canisterNum);

                    Logger.WriteDebug($"Canister {canisterNum} Load Re-try Initiated");

                    SmartFeeder.RecoveryCount[canisterNum]++;
                    SmartFeeder.InRecovery = false;
                }, TaskContinuationOptions.OnlyOnCanceled);*/

                // Alarm out when loading times out
                if (!task.Wait(config.LoadTimeOut * 1000))
                {
                    CanisterStop(canisterNum);
                    var error = CanisterGenericError(canisterNum, "Load Timeout");
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.FILAMENT_LOAD_TIMEOUT, "Load Canister", error));
                    return false;
                }

                // Only allow execution flow to continue after retraction is done 
                while (SmartFeeder.InRecovery) Thread.Sleep(100);

                // Release resources used by current instance of Task
                ctSourceCanister[canisterNum].Dispose();

                Thread.Sleep(700); // This delay is needed and 700 ms seems to be the samllest value that works
            }

            // Error out when recovery has exceeded attempt limit
            if (SmartFeeder.RecoveryCount[canisterNum] >= SmartFeeder.RecoveryMax)
            {
                var error = CanisterGenericError(canisterNum, $"Canister {canisterNum} Has Exceeded Torque Error Recovery Max Try");
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SMARTFEEDER_TORQUE_ERROR, "Canister Recover", error));
                return false;
            }

            SmartFeeder.StartAutoFeed(canisterNum);
            return true;
        }

        /// <summary>
        /// Returns true if Unload was successful
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        public bool CanisterUnload(int canisterNum)
        {
            ctSourceCanister[canisterNum] = new CancellationTokenSource();

            var ct = ctSourceCanister[canisterNum].Token;

            SmartFeeder.TorqueErrorDetected += FireCancellationToken;

            var config = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}");

            int thID = GetToolheadFromCanister(canisterNum);


            // Try to Load canister
            if (!SmartFeeder.Unload(canisterNum, CanisterJogSpeed))
            {
                var error = CanisterGenericError(canisterNum, "Canister could not Unload");
                Logger.WriteError(error);
                return false;
            }

            // Wait for canister to unload
            var task = Task.Run(async () =>
            {
                while (GetCanisterState(canisterNum) != CanisterState.Empty)
                {
                    if (ct.IsCancellationRequested)
                    {
                        Logger.WriteDebug("Canister UnLoad Cancelled");
                        SmartFeeder.Stop(canisterNum);
                        return;
                    }
                    await Task.Delay(500);
                }
            }, ct);

            if (!task.Wait(config.UnLoadTimeOut * 1000))
            {
                SmartFeeder.Stop(canisterNum);
                var error = CanisterGenericError(canisterNum, "Unload Timeout");
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.FILAMENT_LOAD_TIMEOUT, "UnLoad Canister", error));
                return false;
            }

            return true;
        }

        public void CanisterJog(int canisterNum, Directions direction)
        {
            switch (direction)
            {
                case Directions.POSITIVE:
                    SmartFeeder.Jog(canisterNum, CanisterJogSpeed);
                    break;
                case Directions.NEGATIVE:
                    SmartFeeder.Jog(canisterNum, -CanisterJogSpeed);
                    break;
            }
        }

        public void CanisterStop(int canisterNum)
        {
            ctSourceCanister[canisterNum]?.Cancel();
            SmartFeeder.Stop(canisterNum);
        }

        public CanisterState GetCanisterState(int canisterNum)
        {

            return SmartFeeder.GetState(canisterNum);
        }

        public bool CanisterSetAuto(int canisterNum)
        {
            return SmartFeeder.StartAutoFeed(canisterNum);
        }

        public void RecoverCanisters(int Canister) {
            SmartFeeder.ResetMotor(Canister);
        }

        public int GetCanisterNumber() {
            return SmartFeeder.NumberOfCanisters;
        }
        #endregion SmartFeeder

        public override void Connect()
        {
            base.Connect();

            if (!InitializeSmartFeeder())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION, "Smart Feeder", "Smart Feeder connection error"));
            if (!InitializeIOBoard())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION, "IO Board", "IO Board connection error"));
            if (!InitializePwmBoard())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION, "Interface Board", "Interface Board connection error"));

            _peripheralsController = new PeripheralsMonitor(new List<IMonitorClient>()
            {
                //new UdpSocketClient(this, TimeSpan.FromMilliseconds(1000)),
                new BuildVolumeTemperatureClient(this, BuildVolumeBlowerSettings.ControlPeriod),
                new CanisterWatchdogClient(this, TimeSpan.FromMilliseconds(5000)),
            });

            _peripheralsController.Start(true);

            _statusMonitor.OnCycleEnded += Monitor.DoMonitorActions;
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

                Logger.WriteInfo("Fan Board Setup");
            }
            return connected;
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
                device.DutyCycle = dutyCycle.Clamp(minSpeed, maxSpeed);
                device.Enable = true;
            }
        }

        public void SetPartBlowerFans(int fanSpeed, ToolHeadId toolHeadId)
        {
            var fan2 = HardwareDevices.Single<PwmFan2>();
            var fan4 = HardwareDevices.Single<PwmFan4>();

            switch (toolHeadId)
            {
                case ToolHeadId.T0:

                    fan2.Enable = fanSpeed > 0;
                    fan2.DutyCycle = fanSpeed;

                    break;

                case ToolHeadId.T1:

                    fan4.Enable = fanSpeed > 0;
                    fan4.DutyCycle = fanSpeed;

                    break;
            }
        }

        public void UpdatePartBlowerFans()
        {
            var fan2 = HardwareDevices.Single<PwmFan2>();
            var fan4 = HardwareDevices.Single<PwmFan4>();

            fan2.Enable = _toolHeads[0].PartFan.Enable;
            fan2.DutyCycle = _toolHeads[0].PartFan.DutyCycle;

            fan4.Enable = _toolHeads[1].PartFan.Enable;
            fan4.DutyCycle = _toolHeads[1].PartFan.DutyCycle;
        }

        public void ShutOffPartBlowerFans()
        {
            var fan2 = HardwareDevices.Single<PwmFan2>();
            var fan4 = HardwareDevices.Single<PwmFan4>();

            fan2.DutyCycle = (int)ON_OFF.OFF;
            fan4.DutyCycle = (int)ON_OFF.OFF;
        }

        public void ControlHeatbreakFan(double h0Temp, double h1Temp)
        {
            var fan1 = HardwareDevices.Single<PwmFan1>();
            var fan3 = HardwareDevices.Single<PwmFan3>();

            fan1.Enable = h0Temp > 40.0;
            fan3.Enable = h1Temp > 40.0;
        }

        public void SetBuildVolumeLights(bool lightsChecked)
        {
            foreach (var device in HardwareDevices.All<IPwmLight>())
            {
                device.Enable = lightsChecked;
            }

            Logger.WriteInfo($"Build Volume Lights {(lightsChecked ? "Enabled" : "Disabled")}");
        }

        public void StartDither()
        {
            (SwapAxis as SwapAxis).StartDither();
        }

        public void StopDither()
        {
            CurrentToolHead.Extruder.Stop();
        }

        public override void CalibrateAxesMaxLimit()
        {
            _mre.Set();

            // Iterate through X, Y and Z axis max limit calibration routine
            foreach (var axis in MainAxes)
            {
                // Initialize axis name
                string axisName = null;
                if (axis == X0) axisName = "X";
                if (axis == Y0) axisName = "Y";
                if (axis == Z0) axisName = "Z";

                // Start user program max limit routine
                Logger.WriteDebug($"Starting {axisName} Axis Max Limit Calibration");
                axis.StartMaxLimitRoutine();
                Thread.Sleep(100);
                Console.WriteLine("Calibrating");

                // Monitor if max limit routine finishes within desired time span
                Task task = Task.Run(() =>
                {
                    while (axis.GetMaxLimitRoutineStatus)
                    {
                        if (!_mre.WaitOne(100)) return;
                    }
                });

                // Error out if max limit routine has timed out
                if (!task.Wait((int)EventSettings.TimeOut_AxisCalibration))
                {
                    AbortCalibrationRoutine();
                    string location = $"{axisName} Axis";
                    string message = "Max limit routine has timed out";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.AXES_CALIBRATION_ERROR, location, message));
                    return;
                }

                // Retrieve sampled max limit position
                double sample = axis.GetMaxLimitSample;

                axis.MoveAbsolute(sample - 1, axisName == "Z" ? ZSpeed : XYSpeed);
                axis.MaxPositionLimit = sample;

                // Save sampled position to json file
                string file = $"{ConfigFilePath}{HseFilePathCommon.AGITO_FOLDER}{HseFilePathCommon.AXES_FOLDER}{axisName}.json";
                switch (axisName)
                {
                    case "X":
                        X0 xSettings = Settings.X0.Load(file);
                        xSettings.MaxPositionLimit = sample;
                        xSettings.Save();
                        break;

                    case "Y":
                        Y0 ySettings = Settings.Y0.Load(file);
                        ySettings.MaxPositionLimit = sample;
                        ySettings.Save();
                        break;

                    case "Z":
                        Z1 zSettings = Settings.Z1.Load(file);
                        zSettings.MaxPositionLimit = sample;
                        zSettings.Save();
                        break;
                }

                Console.WriteLine($"Axis {axisName} Max Limit  = {sample}");
            }
        }

        public string Describe(string Preface = "") { return Preface + "MainWindow"; }

        #endregion Public

        #region Protected

        protected override void CheckAlarms()
        {
            TaskEvent Task = null;

            // General Axes Errors
            foreach (IToolAlarm thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisCriticalError)
                {
                    DoOneEvent(HseEvents.AXES_CRITICAL_ERRORS, $"ToolHead {thAlarm.ID}", thAlarm.ReportVendorError(), ref Task);
                }
                else if ((ReportedEvents & HseEvents.AXES_CRITICAL_ERRORS) != 0)
                {
                    ReportedEvents &= ~HseEvents.AXES_CRITICAL_ERRORS;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_CRITICAL_ERRORS,
                                                                                    $"ToolHead {thAlarm.ID}", ""), Task);
                    continue;
                }

                if (thAlarm.isAxisNonCriticalError)
                { 
                    DoOneEvent(HseEvents.AXES_NON_CRITICAL_ERROR, $"ToolHead {thAlarm.ID}", thAlarm.ReportVendorError(), ref Task);
                }
                else if ((ReportedEvents & HseEvents.AXES_NON_CRITICAL_ERROR) != 0)
                {
                    ReportedEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_NON_CRITICAL_ERROR,
                                                                                    $"ToolHead {thAlarm.ID}", ""), Task);
                }
            }

            // General Controller Errors
            foreach (AgitoControllerAlarms controller in ControllerAlarmList)
            {
                //bdc System.Diagnostics.Debug.WriteLine($"ControllerErrorCode: {controller.ControllerErrorCode}");

                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    DoOneEvent(HseEvents.USER_PROGRAM_ERROR, $"Controller {controller.ID}", $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.USER_PROGRAM_ERROR) != 0)
                {
                    ReportedEvents &= ~HseEvents.USER_PROGRAM_ERROR;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.USER_PROGRAM_ERROR,
                                                                                    $"Controller {controller.ID}", ""), Task);
                }

                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    DoOneEvent(HseEvents.COMMUNICATION, $"Controller {controller.ID}", $"{controller.ControllerErrorCode}", ref Task);
                }
                else if ((ReportedEvents & HseEvents.COMMUNICATION) != 0)
                {
                    ReportedEvents &= ~HseEvents.COMMUNICATION;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.COMMUNICATION,
                                                                                    $"Controller {controller.ID}", ""), Task);
                }

                if (controller.BoardTempX.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, X Amplifier", "X axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, X Amplifier", ""), Task);
                }
                //bdc need a separate code for x,y,z
                if (controller.BoardTempY.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, Y Amplifier", "Y axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, Y Amplifier", ""), Task);
                }

                if (controller.BoardTempZ.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, Z Amplifier", "Z axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, Z Amplifier", ""), Task);
                }

                if (controller.BoardTempE.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, E Amplifier", "E axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, E Amplifier", ""), Task);
                }

                if (controller.BoardTempH0.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, H0 Amplifier", "Hozzle0 axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, H0 Amplifier", ""), Task);
                }

                if (controller.BoardTempH1.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, H1 Amplifier", "Hozzle1 axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, H1 Amplifier", ""), Task);
                }

                if (controller.BoardTempSwap.Value > EventSettings.BoardTempAlert)
                {
                    DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, $"Controller {controller.ID}, Swap Amplifier", "Hozzle swap axis amplifier is overheating", ref Task);
                }
                else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
                {
                    ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                    $"Controller {controller.ID}, Swap Amplifier", ""), Task);
                }
            }

            //Peripherals on controller
            var hse240ToolAlarms = (ToolHeadAlarmsList[0] as Hse240ToolheadAlarms);
            if (hse240ToolAlarms.HozzleSafety.Value || hse240ToolAlarms.HozzleSafety1.Value)
            {
                var location = hse240ToolAlarms.HozzleSafety.Value ? "H0 " : "";
                location += hse240ToolAlarms.HozzleSafety1.Value ? "H1 " : "";
                DoOneEvent(HseEvents.HOZZLE_SAFETY_BOARD, $"{location}", "Hozzle Temperature read is out of limits or disconnected", ref Task);
            }
            else if ((ReportedEvents & HseEvents.HOZZLE_SAFETY_BOARD) != 0)
            {
                ReportedEvents &= ~HseEvents.HOZZLE_SAFETY_BOARD;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.HOZZLE_SAFETY_BOARD,
                                                                                "H0 or H1", ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }

        protected override void CheckPeripheralMcodeStatus()
        {
            if (_statusMonitor == null)
            {
                return;
            }

            //Reset Watchdog
            Messenger101.SetRegister<int>(Registers240.Controller101.WATCHDOG_COUNTER, 0);

            var bvHeater1 = HardwareDevices.Single<OuterBedHeater>(); // Left RTD and left 3 heater bank
            var bvHeater2 = HardwareDevices.Single<InfraredHeater1>(); // Right RTD and right 3 heater bank
            var bvHeater3 = HardwareDevices.Single<InfraredHeater2>(); // Back RTD and back heater

            foreach (var mCode in PeripheralMCode)
            {
                // Find the request/setpoint parameters only S arguments and iterate through those. 
                var sArgRequestSetList = mCode.Value.RequestSetParameterList.Where(x => x.CodeChar == 'S');

                foreach (var requestSetParam in sArgRequestSetList)
                {
                    // Check if the request has been set for this argument and head for this MCode.
                    if (!requestSetParam.RequestMonitor.Value)
                    {
                        continue;
                    }

                    var mcodeSetpoint = requestSetParam.SetpointMonitor.Value;
                    var mCodeSArgumentRequestRegister = requestSetParam.RequestRegister.ToString();

                    if (mCode.Key == 106)
                    {
                        SetPartBlowerFans((int)mcodeSetpoint, requestSetParam.ToolheadId);

                        Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                    }
                    else if (mCode.Key == 107)
                    {
                        SetPartBlowerFans(0, requestSetParam.ToolheadId);

                        Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                    }
                    else if (mCode.Key == 140 || mCode.Key == 141)
                    {
                        var maxHeaterTemp = 200;

                        mcodeSetpoint = mcodeSetpoint > maxHeaterTemp ? maxHeaterTemp : mcodeSetpoint;

                        if (mCode.Key == 140)
                        {
                            // Get bed heater object.
                            var bedHeater = HardwareDevices.Single<InnerBedHeater>();

                            // Set and enable commanded bed temp.
                            bedHeater.Setpoint = mcodeSetpoint;
                            bedHeater.Enable = true;
                        }
                        else if (mCode.Key == 141)
                        {
                            // Multiply by predefined scaler 
                            mcodeSetpoint *= BuildVolumeHeaterSettings.BuildVolumeTempScaler;

                            // Set each build volume heater with its offset stored in configs.
                            bvHeater1.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH1Offset;
                            bvHeater2.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH2Offset;
                            bvHeater3.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH3Offset;

                            // Enable
                            bvHeater1.Enable = true;
                            bvHeater2.Enable = true;
                            bvHeater3.Enable = true;

                            SetAllBuildVolumeBlowerFans(BuildVolumeBlowerSettings.AutoOnSpeed);
                        }

                        // Write the request register flag back to 0. 
                        Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                    }
                    else if (mCode.Key == 190 || mCode.Key == 191)
                    {
                        var maxDeviationFromSetTemp = 2.0;
                        var maxHeaterTemp = 200;

                        mcodeSetpoint = mcodeSetpoint > maxHeaterTemp ? maxHeaterTemp : mcodeSetpoint;

                        if (mCode.Key == 190)
                        {
                            var bedHeater = HardwareDevices.Single<InnerBedHeater>();

                            bedHeater.Setpoint = mcodeSetpoint;
                            bedHeater.Enable = true;

                            // If we are within temp, write the request register flag back to 0, which unblocks the MCode. 
                            if (Math.Abs(bedHeater.Temperature - mcodeSetpoint) < maxDeviationFromSetTemp)
                            {
                                Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                            }
                        }
                        else if (mCode.Key == 191)
                        {
                            // Multiply by predefined scaler 
                            mcodeSetpoint *= BuildVolumeHeaterSettings.BuildVolumeTempScaler;

                            // Set each build volume heater with its offset stored in configs.
                            bvHeater1.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH1Offset;
                            bvHeater2.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH2Offset;
                            bvHeater3.Setpoint = mcodeSetpoint + BuildVolumeHeaterSettings.BuildVolumeH3Offset;

                            // Enable
                            bvHeater1.Enable = true;
                            bvHeater2.Enable = true;
                            bvHeater3.Enable = true;

                            SetAllBuildVolumeBlowerFans(BuildVolumeBlowerSettings.AutoOnSpeed);

                            // If we are within temp, write the request register flag back to 0, which unblocks the MCode. 
                            if (Math.Abs(bvHeater1.Temperature - mcodeSetpoint) < maxDeviationFromSetTemp &&
                                Math.Abs(bvHeater2.Temperature - mcodeSetpoint) < maxDeviationFromSetTemp &&
                                Math.Abs(bvHeater3.Temperature - mcodeSetpoint) < maxDeviationFromSetTemp)
                            {
                                Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                            }
                        }
                    }
                }
            }
        }

        protected void ConfigureLogger(Controller controller)
        {
            int check = controller.InitialConfiguration.DataLoggerGap;
            controller.DataLogger.Gap = check;
            controller.DataLogger.LogMode = controller.InitialConfiguration.DataLoggerMode;
            controller.DataLogger.UploadRefreshPeriod = controller.InitialConfiguration.UploadRefreshPeriod;
            controller.AxesList.RemoveAll(s => s.PortId == H0.PortId || s.PortId == H1.PortId); // Remove Heaters from axis list so they can be manually added below. 
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);

            //// Port     A B C D E  F  G      H
            //// Group    1 2 3 4 5  6  7      8
            //// Axis     X Y Z E H0 H1 Swap  Misc

            // H0
            Register tempRef = new Register(Registers240.Controller101.TEMPERATURE_REFERENCE_H0);
            Register temp = new Register(Registers240.Controller101.TEMPERATURE_H0);
            Register partFanDuty = new Register(Registers240.Controller101.PART_FAN_T0_DUTY);
            Register partFanEnable = new Register(Registers240.Controller101.PART_FAN_T0_ENABLE);
            Axis fanAxis = new Axis(partFanDuty.PortId, Messenger101);
            int group = (int)Heaters[0].PortId + 1;
            controller.DataLogger.ConfigureLogDataEntry(Heaters[0], $"{tempRef.ArrayType}", isArray: true, tempRef.Index, group, 1);
            controller.DataLogger.ConfigureLogDataEntry(Heaters[0], $"{temp.ArrayType}", isArray: true, temp.Index, group, 2);
            controller.DataLogger.ConfigureLogDataEntry(fanAxis, $"{partFanDuty.ArrayType}", isArray: true, partFanDuty.Index, group, 3);
            controller.DataLogger.ConfigureLogDataEntry(fanAxis, $"{partFanEnable.ArrayType}", isArray: true, partFanEnable.Index, group, 4);
            controller.DataLogger.ConfigureLogDataEntry(Heaters[0], $"MotorCurr", isArray: false, 0, group, 5);

            // H1
            tempRef = new Register(Registers240.Controller101.TEMPERATURE_REFERENCE_H1);
            temp = new Register(Registers240.Controller101.TEMPERATURE_H1);
            partFanDuty = new Register(Registers240.Controller101.PART_FAN_T1_DUTY);
            partFanEnable = new Register(Registers240.Controller101.PART_FAN_T1_ENABLE);
            fanAxis = new Axis(partFanDuty.PortId, Messenger101);
            group = (int)Heaters[1].PortId + 1;
            controller.DataLogger.ConfigureLogDataEntry(Heaters[1], $"{tempRef.ArrayType}", isArray: true, tempRef.Index, group, 1);
            controller.DataLogger.ConfigureLogDataEntry(Heaters[1], $"{temp.ArrayType}", isArray: true, temp.Index, group, 2);
            controller.DataLogger.ConfigureLogDataEntry(fanAxis, $"{partFanDuty.ArrayType}", isArray: true, partFanDuty.Index, group, 3);
            controller.DataLogger.ConfigureLogDataEntry(fanAxis, $"{partFanEnable.ArrayType}", isArray: true, partFanEnable.Index, group, 4);
            controller.DataLogger.ConfigureLogDataEntry(Heaters[1], $"MotorCurr", isArray: false, 0, group, 5);


            // Swap Axis
            var swapAxis = SwapAxis as Axis;
            group = (int)swapAxis.PortId + 1;
            controller.DataLogger.ConfigureLogDataEntry(swapAxis, "PosRef", false, 0, group, entryNum: 1);
            controller.DataLogger.ConfigureLogDataEntry(swapAxis, "Pos", false, 0, group, entryNum: 2);
            controller.DataLogger.ConfigureLogDataEntry(swapAxis, "dPosRef", false, 0, group, entryNum: 3);
            controller.DataLogger.ConfigureLogDataEntry(swapAxis, "Vel", true, 3, group, entryNum: 4);
            controller.DataLogger.ConfigureLogDataEntry(swapAxis, "MotorCurr", false, 0, group, entryNum: 5);

            // ADD CNC Segment ID
            Register activeHeadReg = new Register(Registers240.Controller101.ACTIVE_TOOL_HEAD);
            group = 8;
            controller.DataLogger.ConfigureLogDataEntry((_toolHeads[0].X as Axis), $"CNCAStatus", isArray: true, index: 9, group: group, 1);
            controller.DataLogger.ConfigureLogDataEntry((_toolHeads[0].X as Axis), $"{activeHeadReg.ArrayType}", isArray: true, activeHeadReg.Index, group, 2);

            // controller.DataLogger.ConfigureLogDataEntry(SwapAxis, $"UserParam", isArray: true, index: 35, group: group, 2);
        }

        protected override void CreatePeripheralStatus()
        {
            LoggerState = new AgitoStatusItem<LoggerState>(Messenger101, "ALoggerStatus[3]", x => (LoggerState)x);
            _statusMonitor.agitoStatusItems.Add(LoggerState);

            CalibrationSensorStatus = new AgitoStatusItem<bool>((CalibrationSensor as AgitoDigitalInput).Axis, "DInPort", x => (x & 1 << (CalibrationSensor as AgitoDigitalInput).InputNum - 1) != 0);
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

        #endregion Protected

        #region Private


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
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                       "Smart Feeder",
                                                       $"Expected Version: {Versions.SmartFeeder}\n Smart Feeder Version:{version}"));
                }
                return true;
            }
            catch (Exception)
            {
                Logger.WriteError($"Not possible to connect to Smart Feeder {SmartFeeder.IpAddress}:{SmartFeeder.Port}");
                return false;
            }
        }
        private bool InitializeIOBoard()
        {
            return Hardware.Data.DataManager.Instance.ConnectIoBoard();
        }

        private void Disconnect(bool disconnecting)
        {
            if (disconnecting)
            {
                Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
                //Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
            }

            _statusMonitor.OnCycleEnded -= Monitor.DoMonitorActions;
            Thread.Sleep(_statusMonitor.RefreshTime);               // Allow last cycle to complete before disconnect

            SmartFeeder.Disconnect();
            _peripheralsController?.Stop(true);
        }


        private void ReloadBedParameters()
        {
            BedSettings = Settings.BedSettings.Load(File.ReadAllText($"{base.ConfigFilePath}{FileNames.BED_PARAMS}"));
        }

        private Axis GetAxisByAxisId(AxisId axisId)
        {
            // Modifying to be

            Axis axis = MainAxes.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                axis = Extruders.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                throw new HseException($"{axisId} is not declared in product");
            return axis;
        }

        private void LoadUnloadAbort(int toolhead)
        {
            SmartFeeder.Stop(toolhead);
            SmartFeeder.Stop(toolhead + 1);

            ToolHeads[toolhead].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()]);
            ToolHeads[toolhead].Extruder.Stop();
        }


        private double GetBuildVolumeMaxTemperature()
        {
            var bvHeater1 = HardwareDevices.Single<OuterBedHeater>();
            var bvHeater2 = HardwareDevices.Single<InfraredHeater1>();
            var bvHeater3 = HardwareDevices.Single<InfraredHeater2>();
            var heaters = new List<IHeater>(3)
            {
                bvHeater1,
                bvHeater2,
                bvHeater3,
            };

            return heaters.Max(t => t.Temperature);
        }


        /// <summary>
        /// Subroutine to sample specific coordinate on the bed
        /// </summary>
        /// <param name="startXY"></param>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        private double SampleBedPoint(double[] startXY, int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            TopoEnable = TopoState.Disabled;
            _mre.Set();

            _currentToolhead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);

            while (_currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            Logger.WriteDebug($"Switching to TOUCH MODE");
            SwapToolhead((ToolHeadId)ActiveToolHeadId, SwapToolheadMode.TOUCH_MODE);
            _toolHeads[ActiveToolHeadId].Extruder.Disable();
            Logger.WriteDebug($"Tool now in TOUCH MODE");

            // Keep nozzle at constant temp
            Logger.WriteDebug($"Tool heating up to reference temp");

            var refTemp = UserSettings.ToolheadStandbyTemps[toolHead];
            _toolHeads[ActiveToolHeadId].Heater.SetTemp(refTemp);
            _toolHeads[ActiveToolHeadId].Heater.Enable();

            while (Math.Abs(_toolHeads[ActiveToolHeadId].Heater.GetTemp() - _toolHeads[ActiveToolHeadId].Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            // Open up negative position limit on Z axis during probe.
            _currentToolhead.Z.SetPositionLimits(BedSettings.MinZ, _currentToolhead.Z.MaxPositionLimit);

            _currentToolhead.X.MoveAbsolute(position: startXY[0], speed: BedSettings.RoutineXYSpeed);
            _currentToolhead.Y.MoveAbsolute(position: startXY[1], speed: BedSettings.RoutineXYSpeed);

            while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            Logger.WriteDebug($"Starting Touch Routine at ({startXY[0]},{startXY[1]})");
            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister(currentToolhead.Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100);

            while (Controller101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString()))
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }

                Logger.WriteDebug($"Sensor Value: {ActiveToolHeadTrigger}");
            }

            if (!_mre.WaitOne(100))
            {
                return double.NaN;
            }

            _currentToolhead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);

            while (_currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            return GetTouchSample();
        }

        /// <summary>
        /// Returns toolhead index 
        /// 0/2 = 0, 1/2 = 0, 2/2 = 1, 3/2 = 1
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        private static int GetToolheadFromCanister(int canisterNum)
        {
            return canisterNum / 2;
        }

        private string CanisterGenericError(int canisterNum, string invalidAction)
        {
            bool hsSensor = SmartFeeder.ToolheadSensors[GetToolheadFromCanister(canisterNum)];
            bool pSensor = SmartFeeder.PreloadSensors[canisterNum];
            return $"Canister {canisterNum}, {invalidAction}, current state: {SmartFeeder.GetState(canisterNum).ToString()}, HS_Sensor[{hsSensor}], preloadSensor[{pSensor}]";
        }


        #endregion Private

        #endregion Methods

        #region Nested

        public class PeripheralsMonitor : MultiClientController
        {
            #region Constructor

            public PeripheralsMonitor(IEnumerable<IMonitorClient> clients) : base(clients)
            {

            }

            public PeripheralsMonitor(IMonitorClient client) : base(client)
            {

            }

            #endregion Constructor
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
                _hse.RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)HseEvents.CANISTER_OPEN, "Smart Feeder", $"Canister {canister.ID} Open"));

                CanisterOpen?.Invoke(this, canister);
            }

            #endregion Methods
        }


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

        public abstract class MonitorClientBase : IMonitorClient
        {
            #region Members

            private static int _id;

            #endregion Members

            #region Properties

            public Action Callback { get; set; }
            public TimeSpan Period { get; set; }
            public Action Stop { get; set; }
            public int Id { get; } = _id++;

            #endregion Properties

            #region Constructor

            public MonitorClientBase(TimeSpan period)
            {
                Callback = new Action(() => { });
                Stop = new Action(() => { });
                Period = period;
            }

            #endregion Constructor

            #region Methods

            protected MonitorClientBase(TimeSpan period, Action callback, Action stop)
            {
                Callback = callback ?? throw new ArgumentNullException(nameof(callback));
                Stop = stop ?? throw new ArgumentNullException(nameof(stop));
                Period = period;
            }

            #endregion Methods
        }

        #endregion Nested
    }
}
