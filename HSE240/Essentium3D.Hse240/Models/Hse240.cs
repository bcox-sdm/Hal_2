using Common.Events;
using Common.GatedEvents;
using CommonApp;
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
using Essentium3D.Hse240.Enumerations;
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
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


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
        protected Register _toolHeadTrigger_Reg;
        protected Register _toolHeadState_Reg;
        private string _featuresPath = $"{HseFilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{HseFilePathCommon.FEATURES_FOLDER}";
        private static int clearCorePort = 8888;
        private IPEndPoint RemoteEndPoint = new IPEndPoint(IPAddress.Parse("172.1.1.8"), clearCorePort);
        private Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        private string _clearCoreMsg = "";
        private Version _clearCoreVersion = new Version();
        private readonly object _lock = new object();
        private Stopwatch trendStopWatch = new Stopwatch();
        private Stopwatch _buildVolumeFanStopwatch = new Stopwatch();
        private BuildVolumeTemperatureController _blowerController;
        private double _totalProbeSamples;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;
        private string resultsDir = "";
        private UdpSocketController _udpSocketController;

        private static InitEventProcessor initEventProcessor;
        public static gRPCEventBridge Bridge;

        #endregion Members

        #region Properties

        // Filament Swap Peripheral
        public BuildVolumeHeaterSettings BuildVolumeHeaterSettings { get; set; }
        public AutoFilamentFeederSettings AutoFilamentFeederSettings { get; internal set; }
        public FilamentSwapSettings FilamentSwapSettings { get; internal set; }

        // Swap Axis Peripheral
        public SwapSettings SwapSettings { get; internal set; }

        // Peripherals

        public SoftEnableSettings SoftEnableSettings { get; internal set; }

        protected SwapAxis SwapAxis { get; set; }
        public bool ToolHeadToggling => SwapAxis.SwapToolHeadList.Any(th => th.IsMoving);

        public bool ActiveToolHeadTrigger => SwapAxis.SwapToolHeadList[(int)_currentToolhead.ID].TouchSensor.GetState().ToLogicalState();

        public ToolheadMode ToolHeadMode_Reg => (ToolheadMode)((Messenger101.GetRegister<int>(_toolHeadState_Reg.ToString()) & 2) >> 1);

        // HSE 240 Properties

        public bool zWasManuallyZeroed { get; set; }

        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;

        public bool IsSynchronized => true;

        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsTouchDone => Messenger101.GetRegister<bool>(_currentToolhead.Reg_TouchDone.ToString());

        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(Registers240.Controller101.TOUCH_DONE_CAL);

        protected AgitoHeater H1 { get; set; }

        protected AgitoToolheadBase T1 { get; set; }

        public double CalibrationMinZ { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers240.Controller101.MIN_Z_CAL)); set => Controller101.SetRegister(Registers240.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value)); }

        public double CalibrationProbeSource { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers240.Controller101.PROBE_SOURCE_CAL)); }

        public ON_OFF StepMode { get { return Controller101.CNCA.StepMode; } set { Controller101.CNCA.StepMode = value; } }

        public int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }

        public string ClearCoreMessage => GetClearCoreMessage();

        public CalibrationSettings CalibrationSettings { get; set; }

        public override HardwareCollection HardwareDevices { get; } = DataManager.Instance.Peripherals;

        public ToolDeflectionSettingsT0 ToolDeflectionSettingsT0 { get; private set; }

        public ToolDeflectionSettingsT1 ToolDeflectionSettingsT1 { get; private set; }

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

        public bool IsHVEnabled =>  !(T0.X as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2) && !(T0.Y as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2) && !(T0.Z as Axis).HWProtectBits.HasFlag(HWProtectBits.STO_2);
        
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

        #region Events

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        #endregion

        public Hse240()
        {
            _eventSettingsCommon = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}");
            _statusSettings = StatusSettings.Load($"{ConfigFilePath}{FileNames.STATUS_PARAMS}");

            MinUserProgramVersion = Versions.MinUp;
            MinFirmwareVersion = Versions.MinFw;

            _log = log4net.LogManager.GetLogger(typeof(Hse240).Name);

            var EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            initEventProcessor = new InitEventProcessor(EventContainers);

            Bridge = new gRPCEventBridge("Hse240", EventContainers);

            Build();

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
            if(IsConnected)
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
            if (_udpSocketController.IsConnected)
            {
                SendMessagetoClearCore("GETVERSION");
                Thread.Sleep(5);
                //TODO: NOT WORKING, MISSING TO FIX
                versions.Add("FilamentFeed", _clearCoreVersion);
            }


            if(Hardware.Data.DataManager.Instance.IsPwmBoardConnected())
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
                status.BedInTemperature     = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.InnerBed) : 110;
                status.BedOutTemperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.OuterBed) : 120;
                status.IR1Temperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR1) : 130 ;
                status.IR2Temperature       = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR2) : 140;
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
                PrintPosition_Reg = new Register(Registers240.Controller101.T0_PrintPosition),
                StartHome_Reg = new Register(Registers240.Controller101.T0_StartHome),
                StartPrintMode_Reg = new Register(Registers240.Controller101.T0_StartPrintMode),
                StartTouchMode_Reg = new Register(Registers240.Controller101.T0_StartTouchMode),
                TouchDistance_Reg = new Register(Registers240.Controller101.T0_TouchDistance),
                JamRecover_Reg = new Register(Registers240.Controller101.T0_JamRecover),
                Dither_Reg = new Register(Registers240.Controller101.Dither),
                StartFlagLift_Reg = new Register(Registers240.Controller101.T0_StartFlagLift),
                FlagLifted_Reg = new Register(Registers240.Controller101.T0_FlagLifted),
                //TouchSensor = new DigitalInput(new Axis((PortId)System.Enum.Parse(typeof(PortId), T0.Settings.TouchSensorPort.ToString()), Messenger101), T0.Settings.TouchSensorInputNum) // Gets swap axis Touch sensor PortID from configs.
            };

            var swapT1 = new SwapToolhead(Messenger101)
            {
                PrintPosition_Reg = new Register(Registers240.Controller101.T1_PrintPosition),
                StartHome_Reg = new Register(Registers240.Controller101.T1_StartHome),
                StartPrintMode_Reg = new Register(Registers240.Controller101.T1_StartPrintMode),
                StartTouchMode_Reg = new Register(Registers240.Controller101.T1_StartTouchMode),
                TouchDistance_Reg = new Register(Registers240.Controller101.T1_TouchDistance),
                JamRecover_Reg = new Register(Registers240.Controller101.T1_JamRecover),
                Dither_Reg = new Register(Registers240.Controller101.Dither),
                StartFlagLift_Reg = new Register(Registers240.Controller101.T1_StartFlagLift),
                FlagLifted_Reg = new Register(Registers240.Controller101.T1_FlagLifted),
                //TouchSensor = new DigitalInput(new Axis((PortId)System.Enum.Parse(typeof(PortId), T1.Settings.TouchSensorPort.ToString()), Messenger101), T1.Settings.TouchSensorInputNum) // Gets swap axis Touch sensor PortID from configs.
            };

            SwapAxis = new SwapAxis(PortId.G, Messenger101, new List<SwapToolhead> { swapT0, swapT1 })
            {
                FastHome_Reg = new Register(Registers240.Controller101.FastHome),
                SlowHome_Reg = new Register(Registers240.Controller101.SlowHome),
                SwapSpeed_Reg = new Register(Registers240.Controller101.SwapSpeed),
                T0ToReference_Reg = new Register(Registers240.Controller101.T0ToReference),
                T1ToReference_Reg = new Register(Registers240.Controller101.T1ToReference),
                ActiveHead_Reg = new Register(Registers240.Controller101.ACTIVE_TOOL_HEAD),
                JamRecoverSpeed_Reg = new Register(Registers240.Controller101.JamRecoverSpeed),
                T0_JamRecoverDistance_Reg = new Register(Registers240.Controller101.T0_JamRecoverDistance),
                T1_JamRecoverDistance_Reg = new Register(Registers240.Controller101.T1_JamRecoverDistance),
                DitherRate_Reg = new Register(Registers240.Controller101.DitherRate_Reg),
                DitherAmplitude_Reg = new Register(Registers240.Controller101.DitherAmplitude_Reg),
                DitherWait_Reg = new Register(Registers240.Controller101.DitherWait_Reg),
                SwapMaxTries_Reg = new Register(Registers240.Controller101.SwapMaxTries_Reg)
            };

            var partFanT0 = new AgitoSlowPwm(Messenger101, new Register(Registers240.Controller101.PART_FAN_T0_ENABLE), new Register(Registers240.Controller101.PART_FAN_T0_DUTY));

            T0 = new AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis }, E0, H0, partFanT0, settingsT0);
            T0.Reg_StartTouchRoutine = new Register(Registers240.Controller101.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(Registers240.Controller101.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(Registers240.Controller101.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(Registers240.Controller101.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Registers240.Controller101.HOZZLE_CTE_DEN_T0);
            T0.Reg_RefTemp = new Register(Registers240.Controller101.HOZZLE_REF_TEMP_T0);

            var partFanT1 = new AgitoSlowPwm(Messenger101, new Register(Registers240.Controller101.PART_FAN_T1_ENABLE), new Register(Registers240.Controller101.PART_FAN_T1_DUTY));

            T1 = new AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis }, E0, H1, partFanT1, settingsT1);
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

            _toolHeadTrigger_Reg = new Register(Registers240.Controller101.TOOL_HEAD_TRIGGER);
            _toolHeadState_Reg = new Register(Registers240.Controller101.HEAD_STATE);

            InitializeIOBoard();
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
            AutoFilamentFeederSettings = AutoFilamentFeederSettings.Load($"{_featuresPath}{FileNames.AUTOFILAMENT_FEEDER_PARAMS}").Backup().Save();
            SoftEnableSettings = SoftEnableSettings.Load($"{_featuresPath}{FileNames.MACHINE_SOFT_ENABLE_CONFIG}").Backup().Save();
            FilamentSwapSettings = FilamentSwapSettings.Load($"{_featuresPath}{FileNames.FILAMENT_PARAMS}").Backup().Save();
            CalibrationSettings = CalibrationSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_PARAMS}").Backup().Save();
            SwapSettings = SwapSettings.Load($"{_featuresPath}{FileNames.SWAP_PARAMS}").Backup().Save();
            BuildVolumeHeaterSettings = BuildVolumeHeaterSettings.Load($"{_featuresPath}{FileNames.BUILD_VOLUME_HEATER_CONFIG}").Backup().Save();
            ToolDeflectionSettingsT0 = ToolDeflectionSettingsT0.Load($"{_featuresPath}{FileNames.TriggerDistanceSettingsT0}").Backup().Save();
            ToolDeflectionSettingsT1 = ToolDeflectionSettingsT1.Load($"{_featuresPath}{FileNames.TriggerDistanceSettingsT1}").Backup().Save();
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

            // Add all product specific Status
            CNCStatus = new AgitoCncStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCncStatus).CreateStatusList());

            //SwapAxisStatus = new AgitoSwapAxisStatus(SwapAxis);
            //_statusMonitor.agitoStatusItems.AddRange((SwapAxisStatus as AgitoSwapAxisStatus).CreateStatusList());

            CreatePeripheralStatus();

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();

            _blowerController = new BuildVolumeTemperatureController(this, BuildVolumeBlowerSettings.ControlPeriod);
            _udpSocketController = new UdpSocketController(this, TimeSpan.FromMilliseconds(1000));
            _udpSocketController.Start(true);
            _blowerController.Start(true);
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

        public bool StartTouchRoutine(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Verify active touch sensor state before touch sequence starts
            if (SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState().ToLogicalState())
            {
                return false;
            }

            SetZLimits();

            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            // Enable swap axis to make sure the cam is rigid
            SwapAxis.Enable();

            Logger.WriteInfo($"Starting Touch Routine");
            Z0.Enable();
            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister(currentToolhead.Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100);
            Console.WriteLine("Probing");

            // Monitor if touch routine finishes within a period of time
            Task task = Task.Run(() =>
            {
                while (Controller101.GetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString()))
                {
                    Task.Delay(100).Wait();
                    Logger.WriteInfo($"Sensor Value: {SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState().ToLogicalState()}");
                }
            });

            return task.Wait((int)EventSettings.TimeOut_TouchSensor) ? true : false;
        }

        public double StartTouchRoutine(double[] startXY, int toolHead = -1)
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
            SetToolhead((ToolHeadId)ActiveToolHeadId, ToolheadMode.TOUCH_MODE);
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


        public override void StartStatusMonitor()
        {
            base.StartStatusMonitor();
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_COUNTER, 0);
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_ALARM, 0);
        }

        public bool StartCalibrationTouchRoutine(int toolHead = -1)
        {
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Verify active touch sensor state before touch sequence starts
            if (SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState().ToLogicalState() && !Controller101.GetRegister<bool>(SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].FlagLifted_Reg.ToString()))
            {
                return false;
            }

            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            // Enable swap axis to make sure the cam is rigid
            SwapAxis.Enable();

            Logger.WriteDebug($"Starting Calibration Touch Routine");
            Z0.Enable();
            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
            Console.Write("Probing");

            // Monitor if touch routine finishes within a period of time
            Task task = Task.Run(() =>
            {
                // Wait for routine
                while (!IsCalibrationTouchActive)
                {
                    Task.Delay(100).Wait();
                    Logger.WriteDebug($"Sensor: {CalibrationSensor.GetState()}");
                }
            });

            return task.Wait((int)EventSettings.TimeOut_TouchSensor) ? true : false;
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

            var Z1 = StartTouchRoutine(bedSupportLeft);
            var Z2 = StartTouchRoutine(bedSupportCenter);
            var Z3 = StartTouchRoutine(bedSupportRight);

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

        public void ApplyZOffsets(double z_offsets)
        {
            Z1 z1Settings = Z1.Load($"{_axisFilePath}{FileNames.Z}");

            //Update Machine Parameters
            _currentToolhead.Z.HomePosition += Math.Round(z_offsets, 3);
            double newZmaxLimt = Math.Round(_currentToolhead.Z.HomePosition + BedSettings.MaxLimOffset, 0); // Set Z max limit to ZHome + 1mm.
            _currentToolhead.Z.SetPositionLimits(_currentToolhead.Z.MinPositionLimit, newZmaxLimt);

            z1Settings.HomePosition = _currentToolhead.Z.HomePosition;
            z1Settings.MaxPositionLimit = newZmaxLimt;

            // serialize JSON directly to a file
            z1Settings.Save();
            //File.WriteAllText(ZParamsFP, JsonConvert.SerializeObject(Zconfiguration, Formatting.Indented));

            // Update limits
            SetDefaultLimits();

            _currentToolhead.Z.Disable();
            _currentToolhead.Z.SetPosition(_currentToolhead.Z.Position + z_offsets);
            _currentToolhead.Z.Enable();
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

            SetToolhead((ToolHeadId)ActiveToolHeadId, ToolheadMode.TOUCH_MODE);

            Logger.WriteDebug($"Tool now in touch mode");

            _currentToolhead.X.Enable();
            _currentToolhead.Y.Enable();
            _currentToolhead.Z.Enable();

            Logger.WriteDebug($"X, Y, and Z motors enabled");

            double refTemp = UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()];
            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[ActiveToolHeadId].Heater.SetTemp(refTemp);
            _toolHeads[ActiveToolHeadId].Heater.Enable();
            _toolHeads[ActiveToolHeadId].Extruder.Disable();

            Logger.WriteDebug($"Tool heating up");

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[ActiveToolHeadId].Heater.GetTemp() - _toolHeads[0].Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100))
                {
                    return;
                }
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
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Move to XY start postion
            _currentToolhead.X.MoveAbsolute(position: BedSettings.RoughTouchPosition[0], speed: BedSettings.RoutineXYSpeed);
            _currentToolhead.Y.MoveAbsolute(position: BedSettings.RoughTouchPosition[1], speed: BedSettings.RoutineXYSpeed);

            while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;

            // Start touch routine and abort if it has failed
            if (!StartTouchRoutine(ActiveToolHeadId))
            {
                AbortCalibrationRoutine();
                string location = "Bed Home Rough Touch";
                string message = $"Touch sensor {(_currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                _currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, _currentToolhead.Z.MaxPositionLimit);
                return;
            }

            if (_mre.WaitOne(100) == false)
                return;

            double sample = GetTouchSample() + _currentToolhead.TriggerDistance;

            if (Math.Abs(sample) > BedSettings.MaxOffsetCompensationLimit)
            {
                AbortCalibrationRoutine();
                string message = $"Rough Touch Error: Offset exceeds limit: Z1:{sample:00.00}";
                OnNonCriticalErrorEvent(new HseEventArgs(Events.NON_CRICITAL_EVENT, message));

                // Open up negative position limit on Z axis during ABL.
                _currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, _currentToolhead.Z.MaxPositionLimit);
                return;
            }


            _currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, _currentToolhead.Z.MaxPositionLimit);
            // Apply the offset
            double zOffsets = -sample;
            ApplyZOffsets(zOffsets);

            // Set the ref temp for CTE in the user programs if this routine runs. 
            Controller101.SetRegister(_currentToolhead.Reg_RefTemp.ToString(), (int)refTemp);


            _currentToolhead.Z.MoveAbsolute(BedSettings.SafeDistance, BedSettings.RoutineZSpeed);// UserParameters.ZSpeed);
            while (_currentToolhead.Z.IsInMotion)
            {
                if (_mre.WaitOne(100) == false)
                    return;
            }
            if (_mre.WaitOne(100) == false)
                return;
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

            SetToolhead((ToolHeadId)toolHead, ToolheadMode.TOUCH_MODE);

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
                OnCriticalErrorEvent(new HseEventArgs(Events.CRITICAL_EVENT, location, message));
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
                OnCriticalErrorEvent(new HseEventArgs(Events.CRITICAL_EVENT, location, message));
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
                //OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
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
                // Initialize values we want calibrated.
                double xT0, yT0, zT0;
                double xT1, yT1, zT1;

                // This was manually found and accounts for the trigger deflection distance and an average bed squishiness. Should be found for different bed surfaces.
                //double deflectionConstant = .06;

                // Start stopwatch so we can time calibration routine
                Stopwatch sw = new Stopwatch();
                sw.Start();

                Park();

                resultsDir = $"offcal{DateTime.Now:yyyy-MM-dd_HH-mm}";
                _totalHeadsCalibrating = 2;
                _currentProbeSample = 0;
                _currentCalibrationStage = 0;
                _currentHeadCalibrating = 0;
                OnRaiseCalibrationProgressUpdate();

                #region T0 Calibration 

                // Move Z down to safe distance to avoid crashing
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, BedMapSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Park Head in X&Y 
                Console.WriteLine("Parking Heads");
                CurrentToolHead.X.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish
                while (CurrentToolHead.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Preheat T0 to reference temp to account for thermal expansion
                Console.WriteLine("Heating T0");
                _toolHeads[0].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[0]);
                _toolHeads[0].Heater.Enable();
                _toolHeads[0].Extruder.Disable();

                // Set T0 to touch mode 
                Console.WriteLine($"Setting T0 to TOUCH MODE");
                SetToolhead(ToolHeadId.T0, ToolheadMode.TOUCH_MODE);

                // Wait for T0 to reach temp
                while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Run T0 XYZ Calibration.
                Console.WriteLine("Starting ToolHeadFlatAutoCalibration for T0");
                (xT0, yT0, zT0) = ToolHeadFlatAutoCalibration(0);
                Console.WriteLine($"Done Calibrating T0 {xT0} {yT0} {zT0}");

                // Run T0 trigger distance routine.
                //Console.WriteLine($"Starting TriggerDistanceCalibration for T0");
                //double lockAndTrigMinZ = CalibrationSettings.MinZ; // Could be source of issues. 
                if (!double.IsNaN(xT0) && !double.IsNaN(yT0) && !double.IsNaN(zT0) && xT0 != -1 && yT0 != -1 && zT0 != -1)
                {
                    //(double T0Zsample, double T0TriggerDistance) = TriggerDistanceCalibration((xT0, yT0, zT0 - lockAndTrigMinZ), minZ: lockAndTrigMinZ, toolHead: 0);
                    
                    double T0TriggerDistance = _toolHeads[0].TriggerDistance;
                    Logger.WriteDebug("T0 Trigger Distance: " + T0TriggerDistance);

                    //var fullTriggerOffset = T0TriggerDistance + ToolDeflectionSettingsT0.DeflectionConstant;

                    if (T0TriggerDistance <= 0 || double.IsNaN(T0TriggerDistance))
                    {
                        Logger.WriteError("T0 Trigger Distance was calculated as less than 0 or NAN. Exiting Cal routine.");
                        return (-1, -1, -1);
                    }

                    //Logger.WriteDebug($"Trigger distance T0 {T0TriggerDistance} + deflection constant {ToolDeflectionSettingsT0.DeflectionConstant} = {fullTriggerOffset}");

                    //_toolHeads[0].TriggerDistance = fullTriggerOffset;
                    //SaveTriggerDistance(0, fullTriggerOffset);
                    SaveStartingCenter(0, (xT0, yT0, zT0 + T0TriggerDistance));
                    //zT0 = T0Zsample;
                }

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

                // Start prepping T1 for cal routine
                _currentHeadCalibrating = 1;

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
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Set T1 to touch mode 
                Console.WriteLine($"Setting T1 to TOUCH MODE");
                SetToolhead(ToolHeadId.T1, ToolheadMode.TOUCH_MODE);

                // Wait for T1 to reach temp
                while (Math.Abs(_toolHeads[1].Heater.GetTemp() - _toolHeads[1].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Run T1 XYZ Calibration.
                Console.WriteLine($"Starting ToolHeadFlatAutoCalibration for T1");
                (xT1, yT1, zT1) = ToolHeadFlatAutoCalibration(1);
                Console.WriteLine($"Done Calibrating T1 {xT1} {yT1} {zT1}");

                // Run T1 lock trigger distance routine.
                Console.WriteLine($"Starting TriggerDistanceCalibration for T1");
                if (!double.IsNaN(xT1) && !double.IsNaN(yT1) && !double.IsNaN(zT1) && xT1 != -1 && yT1 != -1 && zT1 != -1)
                {
                    //(double T1Zsample, double T1TriggerDistance) = TriggerDistanceCalibration((xT1, yT1, zT1 - lockAndTrigMinZ), minZ: lockAndTrigMinZ, toolHead: 1);

                    double T1TriggerDistance = _toolHeads[1].TriggerDistance;
                    Logger.WriteDebug("T1 Trigger Distance: " + T1TriggerDistance);

                    //var fullTriggerOffset = T1TriggerDistance + ToolDeflectionSettingsT1.DeflectionConstant;

                    if (T1TriggerDistance <= 0 || double.IsNaN(T1TriggerDistance))
                    {
                        Logger.WriteError("T1 Trigger Distance was calculated as less than 0 or NAN. Exiting Cal routine.");
                        return (-1, -1, -1);
                    }

                    //Logger.WriteError($"Trigger distance T1 {T1TriggerDistance} + deflection constant {ToolDeflectionSettingsT1.DeflectionConstant} = {fullTriggerOffset}");

                    //_toolHeads[1].TriggerDistance = fullTriggerOffset;
                    //SaveTriggerDistance(1, fullTriggerOffset);
                    SaveStartingCenter(1, (xT1, yT1, zT1 + T1TriggerDistance));
                    //zT1 = T1Zsample;
                }

                // Disable T1 heater to avoid degredation of material.
                _toolHeads[1].Heater.Disable();

                // Wait for heater to cool.
                if (!_mre.WaitOne(100))
                {
                    Logger.WriteDebug("Aborting");
                    return (-1, -1, -1);
                }

                #endregion T1 Calibration

                // Move Z down to safe distance to avoid crashing.
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

                // Wait for Z movement to finish.
                while (CurrentToolHead.Z.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Park Head in X&Y.
                Console.WriteLine("Routine over, parking head");
                CurrentToolHead.X.MoveAbsolute(_toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], _toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(_toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], _toolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish.
                while (CurrentToolHead.IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                        return (-1, -1, -1);
                }

                // Stop timer, routine done.
                sw.Stop();

                // Print offset results of calibration routine.
                Console.WriteLine("Centers:");
                Console.WriteLine($"T0: {xT0:F3} {yT0:F3}");
                Console.WriteLine($"T1: {xT1:F3} {yT1:F3}");
                Console.WriteLine("Offsets (T1 - T0):");
                Console.WriteLine($"x: {xT1 - xT0}");
                Console.WriteLine($"y: {yT1 - yT0}");
                Console.WriteLine($"z: {zT1 - zT0}");
                Console.WriteLine($"Time to calibrate: {sw.Elapsed:g}");

                resultsDir = "";

                // Return offsets.
                var T1Offsets = (xT1 - xT0, yT1 - yT0, zT1 - zT0);
                _toolHeads[1].Offsets = new[] { xT1 - xT0, yT1 - yT0, zT1 - zT0 };
                SaveOffsets(T1Offsets);

                // Set the ref temp for CTE in the user programs if this routine runs. 
                _toolHeads.ForEach(t =>
                {
                    Controller101.SetRegister(t.Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.GetId()]);
                });

                return T1Offsets;
            }
            catch (Exception ex)
            {
                Logger.WriteError($"{ex}");
                Logger.WriteError("Error");
                return (-1, -1, -1);
            }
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

                OnCriticalErrorEvent(new HseEventArgs(Events.SYNC_AXES_ERROR, location, message));

                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
            }

            _mre.Set();

            var safeDistance = 0.00;
            var routineZSpeed = 0.00;
            var routineXYSpeed = 0.00;

            if (isBedMapping)
            {
                CalibrationMinZ = minZ;
                safeDistance = BedMapSettings.SafeDistance;
                routineXYSpeed = BedMapSettings.RoutineXYSpeed;
                routineZSpeed = BedMapSettings.RoutineZSpeed;
            }
            else
            {
                CalibrationMinZ = startZ + minZ;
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
                        if (!StartCalibrationTouchRoutine(toolHead))
                        {
                            AbortCalibrationRoutine();
                            string location = "Grid Probe";
                            string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                            OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        Console.WriteLine("Done");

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
        public (double, double, double) ToolHeadFlatAutoCalibration(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            var startX = _toolHeads[useToolHead].Settings.CalibrationStartPoints[0];
            var startY = _toolHeads[useToolHead].Settings.CalibrationStartPoints[1];
            var startZ = _toolHeads[useToolHead].Settings.CalibrationStartPoints[2];
            var inc = CalibrationSettings.FlatIncrement;
            var n = CalibrationSettings.FlatNumberOfPoints;
            var minZ = CalibrationSettings.MinZ;
            var sensorDiameter = CalibrationSettings.FlatButtonDiameter;

            return ToolHeadFlatAutoCalibration((startX, startY, startZ), inc, n, sensorDiameter, minZ, toolHead);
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
        public (double, double, double) ToolHeadFlatAutoCalibration((double, double, double) startCord, double increment, int n, double sensorDiameter, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;

            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Move Z down to a safe distance
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);
            // Wait for Z move to finish
            while (CurrentToolHead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (-1, -1, -1);
            }

            // Set current tool head to touch mode. 
            Console.WriteLine($"Setting tool to TOUCH MODE");
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);

            _totalCalibrationStages = 2;

            // Go to center of button
            Console.WriteLine($"Moving to center of button");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            // Wait for move to finish
            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (-1, -1, -1);
            }

            // A possible source of problems for calibration routine. 
            #region Find Starting Z
            // This is for find a very accurate starting Z so we do not side load button or take too much time. 

            CalibrationMinZ = 0; // Maybe look into this but has been working. 

            // Start touch routine and abort if it has failed
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Tool Head Flat Auto Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return (-1, -1, -1);
            }

            // I think this is just an extra cautius check for Z motion, may be redundant. 
            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (-1, -1, -1);
            }

            Console.WriteLine("Done");

            double sample = GetCalibrationTouchSample();
            TriggerSourceType source = GetCalibrationTouchSource();  // Opposite tool head trigger is always pressed, so touch source records that. 
            double newStartZ = startZ; // I dont think this needed. 

            // If the source is the button add 0.5 offset from the button
            // If the source is not the button its the zprime sensor so need to add a larger offset plus trigger distance. 
            if (source.HasFlag(TriggerSourceType.SOURCE_CALIBRATION))
            {
                newStartZ = Math.Round(sample + 0.5, 1);

                Console.WriteLine($"Hit Cal Button: Old StartZ: {startZ} New StartZ {newStartZ}");

                startZ = newStartZ;
            }
            else
            {
                newStartZ = Math.Round(sample + currentToolhead.TriggerDistance + 1.1, 1); // This triger distance is not reliable because its not calibrated. 

                Console.WriteLine($"Hit {source}: Old StartZ: {startZ} New StartZ {newStartZ}");

                startZ = newStartZ;
            }
            #endregion

            #region Find XYZ Center of button
            Console.WriteLine($"Start XY probing");
            // X linear probe
            _currentCalibrationStage = 0;

            // Writing MinZ to be slim to avoid angled hozzle contact. 
            minZ = CalibrationSettings.MinZ;

            List<(double, double, double, TriggerSourceType)> xResult = GridProbe((startX - sensorDiameter, startY, startZ), (increment, 0), (n, 1), 1, minZ, toolHead, true, "X").ProbeList;
            if (!_mre.WaitOne(100))
                return (-1, -1, -1);

            // Y linear probe
            _currentCalibrationStage = 1;

            List<(double, double, double, TriggerSourceType)> yResult = GridProbe((startX, startY - sensorDiameter, startZ), (0, increment), (1, n), 1, minZ, toolHead, true, "Y").ProbeList;
            if (!_mre.WaitOne(100))
                return (-1, -1, -1);

            // Calculate results
            double xMaxZ = xResult.Select(p => p.Item3).Max();
            double yMaxZ = yResult.Select(p => p.Item3).Max();
            double maxSample = Math.Max(xMaxZ, yMaxZ); // Defaults furthest from button.Look into what this uses max and not min or average. 

            double xc, yc;

            //Search for edges
            List<(double, double, double, TriggerSourceType)> xButtonProbes = xResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();
            List<(double, double, double, TriggerSourceType)> yButtonProbes = yResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();

            // Check if routine found the button.
            if (xButtonProbes.Count >= 2 && yButtonProbes.Count >= 2)
            {
                double xWidth = xButtonProbes.Select(p => p.Item1).Max() - xButtonProbes.Select(p => p.Item1).Min();
                xc = xButtonProbes.Select(p => p.Item1).Min() + xWidth / 2.0;

                double yWidth = yButtonProbes.Select(p => p.Item2).Max() - yButtonProbes.Select(p => p.Item2).Min();
                yc = yButtonProbes.Select(p => p.Item2).Min() + yWidth / 2.0;
            }
            else
            {
                Logger.WriteError("Calibration Failed to find sensor edge");
                xc = double.NaN;
                yc = double.NaN;
            }

            // Move Z down to safe distance
            Console.WriteLine($"Done probing, moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (-1, -1, -1);
            }

            return (xc, yc, maxSample);
            #endregion
        }

        public bool TriggerDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            #region Setup

            _mre.Set();

            (double startX, double startY, double startZ) = startCord;

            CalibrationMinZ = startZ + minZ; // Open up minimal limit on AGenData[524] minZ_Cal during user program StartCalibrationTouchRoutine //Possible issue. Calibration MinZ will be equal to the startZ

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

            #region Bed Center Touch-up in Touch Mode

            // Set current tool head to touch mode 
            Console.WriteLine($"Set tool to TOUCH MODE");
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);

            // Open up negative position limit on Z axis during touch routine
            currentToolhead.Z.SetPositionLimits(BedSettings.MinZ, currentToolhead.Z.MaxPositionLimit);

            // Move Z to start position
            Console.WriteLine($"Moving Z to start position {BedSettings.RoughTouchPosition[2]:F3}");
            currentToolhead.Z.MoveAbsolute(BedSettings.RoughTouchPosition[2], CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Move XY to bed center position
            Console.WriteLine($"Moving head to {BedSettings.RoughTouchPosition[0]:F2} {BedSettings.RoughTouchPosition[1]:F2}");
            currentToolhead.X.MoveAbsolute(BedSettings.RoughTouchPosition[0], CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(BedSettings.RoughTouchPosition[1], CalibrationSettings.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start touch routine and abort if it has failed
            if (!StartTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            if (!_mre.WaitOne(100)) return false;

            // Restore default position limits on z axis
            currentToolhead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, currentToolhead.Z.MaxPositionLimit);

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double bedCenterTouchSample = GetTouchSampleWithoutTriggerDist();
            TriggerSourceType bedCenterTouchSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {bedCenterTouchSource}");

            #endregion Bed Center Touch-up in Touch Mode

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
            SetToolhead(currentToolhead.ID, ToolheadMode.PRINT_MODE);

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

            // Start calibration sensor touch routine and abort if it has failed
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double touchModeProbeSample = GetCalibrationTouchSample();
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
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);

            // Move Z to start position
            Console.WriteLine($"Moving Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            // Start calibration sensor touch routine and abort if it has failed
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double printModeProbeSample = GetCalibrationTouchSample();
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

            Task task = Task.Run(() =>
            {
                while (Controller101.GetRegister<bool>(SwapAxis.SwapToolHeadList[toolHead].StartFlagLift_Reg.ToString()))
                {
                    Task.Delay(100).Wait();
                }
            });

            // Abort and error out if flag raise routine has timed out
            if (!task.Wait(TimeSpan.FromMilliseconds(8000)/*(int)EventSettings.TimeOut_TouchSensor*/))
            {
                Controller101.SetRegister(SwapAxis.SwapToolHeadList[toolHead].StartFlagLift_Reg.ToString(), false);
                Controller101.SetRegister(SwapAxis.SwapToolHeadList[toolHead].FlagLifted_Reg.ToString(), false); // Reset flag state
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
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
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                Controller101.SetRegister(SwapAxis.SwapToolHeadList[toolHead].FlagLifted_Reg.ToString(), false); // Reset flag state
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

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
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);
            Controller101.SetRegister(SwapAxis.SwapToolHeadList[toolHead].FlagLifted_Reg.ToString(), false); // Reset flag state

            // Verify active touch sensor state
            if (SwapAxis.SwapToolHeadList[toolHead].TouchSensor.GetState().ToLogicalState())
            {
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return false;
            }

            double touchModeFlagUpProbeSample = GetCalibrationTouchSample();
            TriggerSourceType touchModeFlagUpProbeSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {touchModeFlagUpProbeSource}");

            #endregion XYZ Sensor Touch-up in Touch Mode W/ Flag Raised

            #region Trigger Distance Calculation

            double datum = touchModeProbeSample;
            double triggerDistance = touchModeFlagUpProbeSample - printModeProbeSample;
            double tipOffset = printModeProbeSample - touchModeProbeSample;
            double printSurface = printModeProbeSample + tipOffset + triggerDistance;

            SaveTriggerDistance(toolHead, triggerDistance);
            Console.WriteLine($"Trigger Distance Calibration Done: {touchModeFlagUpProbeSample:F3} - {printModeProbeSample:F3} = {triggerDistance:F3}");
            return true;

            #endregion Trigger Distance Calculation
        }

        public (double, double) TriggerDistanceCalibration_((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            #region Setup
            _mre.Set();

            (double startX, double startY, double startZ) = startCord;
            CalibrationMinZ = startZ + minZ; //Possible issue. Calibration MinZ will be equal to the startZ
            AgitoToolheadBase currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Move Z to safe distance.
            Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            #endregion Setup

            #region CalTouch Print Mode
            // Set current tool head to print mode. 
            Console.WriteLine($"Set tool to PRINT MODE");
            SetToolhead(currentToolhead.ID, ToolheadMode.PRINT_MODE);

            // Heat hozzle to reference temp.
            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");
            currentToolhead.Heater.SetTemp(UserSettings.ToolheadStandbyTemps[currentToolhead.GetId()]);
            currentToolhead.Heater.Enable();

            // Wait for hozzle heat up or cool down.
            while (Math.Abs(currentToolhead.Heater.GetTemp() - currentToolhead.Heater.GetSetPoint()) > 10.0)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            // Disable Extruder.
            currentToolhead.Extruder.Disable();

            // Move to start XYZ.
            Console.WriteLine($"Moving head to {startX:F2} {startY:F2}");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            Console.WriteLine($"Moving Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            // Start touch routine and abort if it has failed
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return (double.NaN, double.NaN);
            }

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double calSample = GetCalibrationTouchSample();
            TriggerSourceType touchSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {touchSource}");

            // Move Z to safe distance.
            Console.WriteLine($"First touch done, move Z back to safe distance of {CalibrationSettings.SafeDistance:F2}");
            currentToolhead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            #endregion CalTouch Print Mode

            #region StartTouch Touch Mode

            // Set current tool head to touch mode.
            Console.WriteLine($"Set tool to TOUCH MODE");
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);

            // Move to start Z.
            Console.WriteLine($"Move Z to start position {startZ:F3}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            var triggerIsActive = SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState();

            if (triggerIsActive.ToLogicalState())
            {
                Logger.WriteError("Sensor is already pressed please check the system");
                return (double.NaN, double.NaN);
            }

            // Run Start Touch in Touch Mode.
            Console.WriteLine("Start Touch in TOUCH MODE");

            // Start touch routine and abort if it has failed
            if (!StartTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Trigger Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return (double.NaN, double.NaN);
            }

            if (_mre.WaitOne(100) == false)
                return (double.NaN, double.NaN);

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double touchCalSample = GetTouchSampleWithoutTriggerDist();
            TriggerSourceType calSource = GetCalibrationTouchSource();
            Console.WriteLine($" Source: {calSource}");

            // Move Z to safe distance.
            Console.WriteLine($"Moving Z to safe distance of {startZ:F2}");
            currentToolhead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish.
            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return (double.NaN, double.NaN);
            }

            #endregion StartTouch Touch Mode

            var triggerDistanceOffset = calSample - touchCalSample;
            var deflectionConstant = toolHead == 0 ? ToolDeflectionSettingsT0.DeflectionConstant : ToolDeflectionSettingsT1.DeflectionConstant;
            var fullTriggerDistanceOffset = triggerDistanceOffset + deflectionConstant;

            Console.WriteLine($"Trigger Distance Calibration Done: {calSample:F3} - {touchCalSample:F3} = {triggerDistanceOffset:F3}");

            Console.WriteLine($"Trigger Distance + Deflection Constant = Trigger Distance Offset ({triggerDistanceOffset} + {deflectionConstant} = {fullTriggerDistanceOffset})");

            return (calSample, triggerDistanceOffset);
        }

        public double LockDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            _mre.Set();

            (double startX, double startY, double startZ) = startCord;

            CalibrationMinZ = startZ + minZ;

            var currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            // Set current tool head to print mode. 
            SetToolhead(currentToolhead.ID, ToolheadMode.PRINT_MODE);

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
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Lock Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return double.NaN;
            }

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
            SetToolhead(currentToolhead.ID, ToolheadMode.TOUCH_MODE);

            // Start touch routine and abort if it has failed
            Console.WriteLine("Starting ZPrime Probe");
            if (!StartCalibrationTouchRoutine(toolHead))
            {
                AbortCalibrationRoutine();
                string location = "Lock Distance Calibration";
                string message = $"Touch sensor {(currentToolhead.ID == (ToolHeadId)0 ? "T0" : "T1")} is stuck";
                OnCriticalErrorEvent(new HseEventArgs(Events.TOUCHSENSOR_ERROR, location, message));
                return double.NaN;
            }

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
            SetToolhead(_currentToolhead.ID, ToolheadMode.PRINT_MODE);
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

            _toolHeads.ForEach(t => (t.Extruder as Axis).RptWait = SwapSettings.DitherWait);

            Controller101.CNCA.Start();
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

        public void SetSwapAxisParameters()
        {
            // Set the swap axis registers from configs: TODO: Move this somehwhere more legit. 
            SwapAxis.SwapToolHeadList[0].TouchDistance = SwapSettings.TouchDistance_T0;
            SwapAxis.SwapToolHeadList[1].TouchDistance = SwapSettings.TouchDistance_T1;
            SwapAxis.T0ToReference = SwapSettings.RefDistance_T0;
            SwapAxis.T1ToReference = SwapSettings.RefDistance_T1;
            SwapAxis.DitherRate = SwapSettings.DitherRate;
            SwapAxis.DitherAmplitude = SwapSettings.DitherAmplitude;
            SwapAxis.DitherWait = SwapSettings.DitherWait;
            SwapAxis.SwapMaxTries = SwapSettings.SwapMaxTries;
        }

        public void SetToolhead(ToolHeadId toolHeadID, ToolheadMode mode)
        {
            int currentTool = SwapAxis.ActiveHead;
            Logger.WriteDebug($"Changing toolhead from {currentTool} to {toolHeadID}, {mode}");

            switch (mode)
            {
                case ToolheadMode.PRINT_MODE:
                    SwapAxis.SwapToolHeadList[(int)toolHeadID].SetPrintMode();
                    SwapAxis.ActiveHead = (int)toolHeadID; // do we need this? Yes this writes to the user program and is used there.
                    break;
                case ToolheadMode.TOUCH_MODE:
                    SwapAxis.SwapToolHeadList[(int)toolHeadID].SetTouchMode();
                    SwapAxis.ActiveHead = (int)toolHeadID;
                    break;
                default:
                    break;
            }

            while (ToolHeadToggling)
            {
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

        public void OpenLatestDataLog()
        {
            // JJF -- The product object should not be responsible for OS operations like this one. 
            Process.Start(UserSettings.DefaultTextEditor, $"{Controller101.DataLogger.LogFilePath}{Controller101.DataLogger.LogFileName}");
        }

        public void SendMessagetoClearCore(string msg)
        {
            // Send command to load filament to clearcore. 
            byte[] data = Encoding.ASCII.GetBytes(msg);
            server.SendTo(data, data.Length, SocketFlags.None, RemoteEndPoint);
        }

        public void FeederMotionForPrintReadyCanister(FeederMotion feederMotion)
        {
            string clearCoreMsg = Enum.GetName(typeof(FeederMotion), feederMotion);

            // Send active canister to clear core based on which canister has filamnet loaded to the head and which head is active. 
            if (ActiveToolHeadId == 0)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.ONE] == FeederState.PrintReady)
                    SendMessagetoClearCore(((int)Feeder.ONE).ToString());
                else if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.TWO] == FeederState.PrintReady)
                    SendMessagetoClearCore(((int)Feeder.TWO).ToString());
                else
                    return; // If neither canister has filament in the head, no need to send push command. 
            }
            if (ActiveToolHeadId == 1)
            {
                if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.THREE] == FeederState.PrintReady)
                    SendMessagetoClearCore(((int)Feeder.THREE).ToString());
                else if (AutoFilamentFeederSettings.FeederStates[(int)Feeder.FOUR] == FeederState.PrintReady)
                    SendMessagetoClearCore(((int)Feeder.FOUR).ToString());
                else
                    return; // If neither canister has filament in the head, no need to send push command. 
            }

            // Needed this because I think we were sending two different messages too fast and the second msg was overwriting the first.
            // TODO: change clearcore socket method to handle this better
            Thread.Sleep(10);

            SendMessagetoClearCore(clearCoreMsg); // Send motion command to canister.
        }

        public void ToolHeadExtrude(double velocity)
        {
            CurrentToolHead.Extruder.SetPosition(0);
            if (ActiveToolHeadId == 1)
                CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, velocity);
            if (ActiveToolHeadId == 0)
                CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, velocity);

            // Command the grinder that has filament in the active head, to push up. 
            FeederMotionForPrintReadyCanister(FeederMotion.PUSH);
        }

        public void ToolHeadRetract(double velocity)
        {
            CurrentToolHead.Extruder.SetPosition(0);
            if (ActiveToolHeadId == 1)
                CurrentToolHead.Extruder.JogVelocity(Directions.POSITIVE, velocity);
            if (ActiveToolHeadId == 0)
                CurrentToolHead.Extruder.JogVelocity(Directions.NEGATIVE, velocity);

            // Command the grinder that has filament in the active head, to pull down. 
            FeederMotionForPrintReadyCanister(FeederMotion.PULL);
        }

        public void ToolHeadStopExtruderPath()
        {
            CurrentToolHead.Extruder.Stop();

            // Command the grinder that has filament in the active head, to stop. 
            FeederMotionForPrintReadyCanister(FeederMotion.STOP);
        }

        /// <summary>
        /// Sends a push command to any print ready canister to
        /// make sure the last command to the canister was not a zero velocity command 
        /// </summary>
        public void PushPrintReadyCansiters()
        {
            int feeder = (int)Feeder.ONE;
            foreach (FeederState fs in AutoFilamentFeederSettings.FeederStates)
            {
                if (fs == FeederState.PrintReady)
                {
                    SendMessagetoClearCore(feeder.ToString());
                    Thread.Sleep(5);
                    SendMessagetoClearCore(Enum.GetName(typeof(FeederMotion), FeederMotion.PUSH));
                    Thread.Sleep(5);
                }
                feeder++;
            }
        }

        /// <summary>
        /// Finds which canister ran out. Waits for print motion 
        /// to stop and then starts swap.
        /// </summary>
        /// <param name="runOutSensorReleased"></param>
        /// <returns></returns>
        public bool InPrintSwap(string runOutSensorReleased)
        {
            _mre.Set();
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
            bool isSwapSuccessful = FillamentSwap(canRunout);
            // Add wipe
            Console.WriteLine("At 6");

            return isSwapSuccessful;
        }

        public bool FillamentSwap(Feeder activeCanBeforeSwap)
        {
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
        }

        public bool CanisterLoad(Feeder canisterNum, string canisterMaterial)
        {
            SetFeederTorque(canisterMaterial, MaterialKeys.LOADUNLOADTORQUE);

            ToolHeadId thID = ToolHeadId.T0;
            string canisterName = Enum.GetName(typeof(Feeder), canisterNum);
            if (canisterMaterial == "None")
            {

                Logger.WriteError($"Canister {canisterName} has no material selected.");
                return false;
            }
            try
            {
                _mre.Set();

                // Writes the active canister to the ClearCore. 
                Logger.WriteError("Sending Active canister " + canisterName + "To CleareCore");
                SendMessagetoClearCore(((int)canisterNum).ToString());

                double EPurgeVel = 5;

                // set head based on active canister
                ToolheadMode thMode = ToolheadMode.PRINT_MODE;
                if (canisterNum == Feeder.ONE || canisterNum == Feeder.TWO)
                {
                    thID = ToolHeadId.T0;
                }
                else if (canisterNum == Feeder.THREE || canisterNum == Feeder.FOUR)
                {
                    thID = ToolHeadId.T1;
                }
                else
                {
                    LoadUnloadAbort(canisterNum, thID);
                    return false;
                }

                double xPurge = ToolHeads[(int)thID].ParkParameters[ParkOptions.Purge][(int)ParkArgs.X];
                double yPurge = ToolHeads[(int)thID].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y];

                // Set temp for hozzle
                double loadTemp = FilamentSwapSettings.Materials[canisterMaterial][(int)MaterialKeys.LOADTEMP];
                ToolHeads[(int)thID].Heater.SetTemp(loadTemp);
                ToolHeads[(int)thID].Heater.Enable();


                // Move Z down before moving XY
                double relativeZMove = 20;
                if (ToolHeads[(int)thID].Z.Position < ToolHeads[(int)thID].Z.HomePosition - relativeZMove)
                {
                    ToolHeads[(int)thID].Z.MoveRelative(Directions.POSITIVE, relativeZMove, _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed]);
                    while (ToolHeads[(int)thID].IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            LoadUnloadAbort(canisterNum, thID);
                            return false;
                        }
                    }
                }

                // Move hozzle to bucket for perge
                double purgeXYSpeed = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed];
                ToolHeads[(int)thID].X.MoveAbsolute(xPurge, purgeXYSpeed);
                ToolHeads[(int)thID].Y.MoveAbsolute(yPurge, purgeXYSpeed);
                while (ToolHeads[(int)thID].IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }
                }

                SetToolhead(thID, thMode);    // Command to swap to proper head.

                // wait for hozzle heat up or cool down
                while (Math.Abs(ToolHeads[(int)thID].Heater.GetTemp() - ToolHeads[(int)thID].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }
                }

                // Send command to load filament to clearcore. 
                SendMessagetoClearCore(Enum.GetName(typeof(FeederMotion), FeederMotion.PUSH));

                ToolHeads[(int)thID].Extruder.Stop();
                ToolHeads[(int)thID].Extruder.SetPosition(0);

                //Start running the E axis
                if (thID == ToolHeadId.T1)
                    ToolHeads[(int)thID].Extruder.JogVelocity(Directions.NEGATIVE, EPurgeVel);
                if (thID == ToolHeadId.T0)
                    ToolHeads[(int)thID].Extruder.JogVelocity(Directions.POSITIVE, EPurgeVel);

                // Start timer for max time to complete loading filament.
                var stopLoadWatch = new Stopwatch();
                stopLoadWatch.Start();

                var ECurrentThreshold = (_currentToolhead.Settings as IToolhead240Settings).LoadToruqeThreshold;
                var ECurrentSmoothed = 0.0;
                var maxTimeThreshold = AutoFilamentFeederSettings.MaxTimeLoadSeconds;
                var filamentLoaded = false;
                var instancesToAverage = 10;

                // Check if filament was loaded for set period of time.
                while (stopLoadWatch.Elapsed.TotalSeconds < maxTimeThreshold)
                {
                    // Average the raw current read to avoid peaks.
                    for (var i = 0; i < instancesToAverage; i++)
                    {
                        ECurrentSmoothed += Math.Abs((_toolHeads[(int)thID].Extruder as Axis).MotorCurrent);
                        Thread.Sleep(5);
                        if (!_mre.WaitOne(100))
                        {
                            LoadUnloadAbort(canisterNum, thID);
                            return false;
                        }
                    }

                    ECurrentSmoothed = ECurrentSmoothed / instancesToAverage;
                    Logger.WriteDebug("Smoothed Current: " + ECurrentSmoothed.ToString());

                    // If current is higher than threshold marking load, exit loop with filamentLoaded true.
                    if (ECurrentSmoothed > ECurrentThreshold)
                    {
                        filamentLoaded = true;
                        UpdateCanisterState(canisterNum, FeederState.PrintReady); // Update the state of the canister. 
                        break;
                    }

                    ECurrentSmoothed = 0; //reset for average. 
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }
                }

                ///////////// ----- Change this to a G12 ----------------//////////////////////
                ///////////////////////////////////////////////////////////////////////////////
                if (filamentLoaded)
                {
                    int purgeTime = AutoFilamentFeederSettings.LoadPurgeTimeSeconds;
                    double purgeTemp = FilamentSwapSettings.Materials[canisterMaterial][(int)MaterialKeys.PURGETEMP];
                    ToolHeads[(int)thID].Heater.SetTemp(purgeTemp);

                    //Start running the E axis
                    ToolHeads[(int)thID].Extruder.Stop();
                    while (ToolHeads[(int)thID].Extruder.IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            LoadUnloadAbort(canisterNum, thID);
                            Logger.WriteError("Fillament succesfully loaded but failed during purge.");
                            return true;
                        }
                    }
                    if (thID == ToolHeadId.T1)
                        ToolHeads[(int)thID].Extruder.JogVelocity(Directions.NEGATIVE, EPurgeVel);
                    if (thID == ToolHeadId.T0)
                        ToolHeads[(int)thID].Extruder.JogVelocity(Directions.POSITIVE, EPurgeVel);

                    Stopwatch purgeStopWatch = new Stopwatch();
                    purgeStopWatch.Start();
                    while (purgeStopWatch.Elapsed.TotalSeconds < purgeTime)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            LoadUnloadAbort(canisterNum, thID);
                            Logger.WriteError("Fillament succesfully loaded but failed during purge.");
                            return true;
                        }
                    }
                    ToolHeads[(int)thID].Extruder.Stop();
                    Logger.WriteDebug("Fillament succesfully loaded and purged.");
                    SetFeederTorque(canisterMaterial, MaterialKeys.PRINTTORQUE);
                }
                else
                {
                    LoadUnloadAbort(canisterNum, thID);
                    Logger.WriteError("Fillament did NOT load correctly. Do something different...");
                    return false;
                }

                if (filamentLoaded)
                {
                    ToolHeads[(int)thID].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()]);
                    ToolHeads[(int)thID].Extruder.Stop();
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                LoadUnloadAbort(canisterNum, thID);
                Logger.WriteError(ex.ToString());
                return false;
            }
        }

        public bool CanisterUnload(Feeder canisterNum, string canisterMaterial)
        {
            SetFeederTorque(canisterMaterial, MaterialKeys.LOADUNLOADTORQUE);

            ToolHeadId thID = ToolHeadId.T0;
            string canisterName = Enum.GetName(typeof(Feeder), canisterNum);
            if (canisterMaterial == "None")
            {
                Logger.WriteError($"Canister {canisterName} has no material selected.");
                return false;
            }

            try
            {
                _mre.Set();

                // Send unload canister to clear core. 
                SendMessagetoClearCore(((int)canisterNum).ToString());

                _clearCoreMsg = ""; // Reset CC message before starting routine.

                double EPurgeVel = 5;


                // set head based on active canister
                ToolheadMode thMode = ToolheadMode.PRINT_MODE;
                if (canisterNum == Feeder.ONE || canisterNum == Feeder.TWO)
                {
                    thID = ToolHeadId.T0;
                }
                else if (canisterNum == Feeder.THREE || canisterNum == Feeder.FOUR)
                {
                    thID = ToolHeadId.T1;
                }
                else
                {
                    LoadUnloadAbort(canisterNum, thID);
                    return false;
                }

                double xUnload = ToolHeads[(int)thID].ParkParameters[ParkOptions.Purge][(int)ParkArgs.X];
                double yUnload = ToolHeads[(int)thID].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y];

                // Set temp for hozzle
                double unloadTemp = FilamentSwapSettings.Materials[canisterMaterial][(int)MaterialKeys.UNLOADTEMP];
                ToolHeads[(int)thID].Heater.SetTemp(unloadTemp);
                ToolHeads[(int)thID].Heater.Enable();

                // Move Z down before moving XY
                double relativeZMove = 20;
                if (ToolHeads[(int)thID].Z.Position < ToolHeads[(int)thID].Z.HomePosition - relativeZMove)
                {
                    ToolHeads[(int)thID].Z.MoveRelative(Directions.POSITIVE, relativeZMove, _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed]);
                    while (ToolHeads[(int)thID].IsInMotion)
                    {
                        if (!_mre.WaitOne(100))
                        {
                            LoadUnloadAbort(canisterNum, thID);
                            return false;
                        }
                    }
                }

                // Move hozzle to bucket for perge
                double purgeXYSpeed = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed];
                ToolHeads[(int)thID].X.MoveAbsolute(xUnload, purgeXYSpeed);
                ToolHeads[(int)thID].Y.MoveAbsolute(yUnload, purgeXYSpeed);
                while (ToolHeads[(int)thID].IsInMotion)
                {
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }
                }

                SetToolhead(thID, thMode);    // Command to swap to proper head.

                // wait for hozzle heat up or cool down
                while (Math.Abs(ToolHeads[(int)thID].Heater.GetTemp() - ToolHeads[(int)thID].Heater.GetSetPoint()) > 10.0)
                {
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }
                }


                // Send unload command to clear core
                SendMessagetoClearCore(Enum.GetName(typeof(FeederMotion), FeederMotion.PULL));

                ToolHeads[(int)thID].Extruder.Stop();
                ToolHeads[(int)thID].Extruder.SetPosition(0);
                if (thID == ToolHeadId.T1)
                    ToolHeads[(int)thID].Extruder.JogVelocity(Directions.POSITIVE, EPurgeVel);
                if (thID == ToolHeadId.T0)
                    ToolHeads[(int)thID].Extruder.JogVelocity(Directions.NEGATIVE, EPurgeVel);

                // Start timer for max time to complete loading filament.
                Stopwatch stopWatch = new Stopwatch();
                stopWatch.Start();

                int maxTimeThreshold = AutoFilamentFeederSettings.MaxTimeUnloadSeconds;
                bool filamentUnloaded = false;
                //int instancesToAverage = 10;

                List<double> currentBuff = new List<double>();

                //int slidingAverageWindow = 5000; // Milliseconds
                string canUpperSensor = "UPT_" + ((int)canisterNum).ToString(); // Upper triger x, released. 
                                                                                // Check if filament was loaded for set period of time.
                while (stopWatch.Elapsed.TotalSeconds < maxTimeThreshold)
                {
                    if (_clearCoreMsg == canUpperSensor)
                    {
                        filamentUnloaded = true;
                        UpdateCanisterState(canisterNum, FeederState.NotLoaded);
                        _clearCoreMsg = ""; // Reset CC message.
                        Logger.WriteDebug("Filament Successfully Unloaded.");
                        break;
                    }

                    // Break out if there is an error
                    if (!_mre.WaitOne(100))
                    {
                        LoadUnloadAbort(canisterNum, thID);
                        return false;
                    }

                }

                ToolHeads[(int)thID].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()]);
                ToolHeads[(int)thID].Extruder.Stop();

                if (!filamentUnloaded)
                {
                    LoadUnloadAbort(canisterNum, thID);
                    Logger.WriteError("Filament did NOT unload. Check system and try again.");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LoadUnloadAbort(canisterNum, thID);
                Logger.WriteError(ex.ToString());
                return false;
            }
        }

        public void CanisterJogUpClick()
        {
            SendMessagetoClearCore("JogUpClick");
        }

        public void CanisterJogRelease()
        {
            SendMessagetoClearCore("JogRelease");
        }

        public void CanisterJogDownClick()
        {
            SendMessagetoClearCore("JogDownClick");
        }

        public MaterialKeys FindFeederTorqueType(FeederState feederState)
        {
            switch (feederState)
            {
                case FeederState.PrintReady:
                    {
                        return MaterialKeys.PRINTTORQUE;
                    }
                case FeederState.Preloaded:
                    {
                        return MaterialKeys.LOADUNLOADTORQUE;
                    }
                case FeederState.NotLoaded:
                    {
                        return MaterialKeys.PRELOADTORQUE;
                    }
                default:
                    {
                        return MaterialKeys.LOADTEMP;
                    }
            }
        }

        public void SetFeederTorque(string material, MaterialKeys torqueType)
        {
            if (torqueType == MaterialKeys.PRINTTORQUE)
            {
                var torque = FilamentSwapSettings.Materials[material][(int)torqueType];
                SendMessagetoClearCore(Enum.GetName(typeof(MaterialKeys), torqueType) + ":" + torque.ToString());
            }
            else if (torqueType == MaterialKeys.LOADUNLOADTORQUE)
            {
                var torque = FilamentSwapSettings.Materials[material][(int)torqueType];
                SendMessagetoClearCore(Enum.GetName(typeof(MaterialKeys), torqueType) + ":" + torque.ToString());
            }
            else if (torqueType == MaterialKeys.PRELOADTORQUE)
            {
                var torque = FilamentSwapSettings.Materials[material][(int)torqueType];
                SendMessagetoClearCore(Enum.GetName(typeof(MaterialKeys), torqueType) + ":" + torque.ToString());
            }
        }

        public void InitializeIOBoard()
        {
            Hardware.Data.DataManager.Instance.ConnectIoBoard();
        }

        public void InitializePwmBoard()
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
        }

        /// <summary>
        /// Please restrict the BV Blower Duty to 60% maximum, otherwise it just draws too much current flow and will burn the fuse.
        /// </summary>
        public void SetAllBuildVolumeBlowerFans(double dutyCycle)
        {
            var maxSpeed = BuildVolumeBlowerSettings.MaxSpeed;
            var minSpeed = 0;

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

        public void StartDither(ToolHeadId toolHeadID)
        {
            SwapAxis.SwapToolHeadList[(int)toolHeadID].Dither();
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
                    OnCriticalErrorEvent(new HseEventArgs(Events.AXES_CALIBRATION_ERROR, location, message));
                    return;
                }

                // Retrieve sampled max limit position
                double sample = axis.GetMaxLimitSample;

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

                Console.WriteLine("Done");
            }
        }

        public string Describe(string Preface = "") { return Preface + "MainWindow"; }

        #endregion Public

        #region Protected


        protected override void CheckAlarms()
        {
            var sbMessage = new StringBuilder();

            // General Axes Errors
            foreach (IToolAlarm thAlarm in ToolHeadAlarmsList)
            {
                if (thAlarm.isAxisError)
                {
                    if (thAlarm.isAxisCriticalError)
                    {

                        Events |= Events.AXES_CRITICAL_ERRORS;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                        continue;
                    }
                    if (thAlarm.isAxisNonCriticalError)
                    {

                        Events |= Events.AXES_NON_CRITICAL_ERROR;
                        Location = $"ToolHead {thAlarm.ID}";
                        sbMessage.AppendLine(thAlarm.ReportVendorError());
                    }
                }
            }

            // General Controller Errors
            foreach (AgitoControllerAlarms controller in ControllerAlarmList)
            {
                if (controller.ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
                {
                    Events |= Events.USER_PROGRAM_ERROR;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
                if (controller.ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
                {
                    Events |= Events.COMMUNICATION;
                    Location = $"Controller {controller.ID}";
                    sbMessage.AppendLine($"{controller.ControllerErrorCode}");
                }
                if (controller.BoardTempX.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, X Amplifier";
                    sbMessage.AppendLine($"X axis amplifier is overheating");
                }
                if (controller.BoardTempY.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, Y Amplifier";
                    sbMessage.AppendLine($"Y axis amplifier is overheating");
                }
                if (controller.BoardTempZ.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, Z Amplifier";
                    sbMessage.AppendLine($"Z axis amplifier is overheating");
                }
                if (controller.BoardTempE.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, E Amplifier";
                    sbMessage.AppendLine($"E axis amplifier is overheating");
                }
                if (controller.BoardTempH0.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, H0 Amplifier";
                    sbMessage.AppendLine($"Hozzle0 axis amplifier is overheating");
                }
                if (controller.BoardTempH1.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, H1 Amplifier";
                    sbMessage.AppendLine($"Hozzle1 axis amplifier is overheating");
                }
                if (controller.BoardTempSwap.Value > EventSettings.BoardTempAlert)
                {
                    Events |= Events.AMPLIFIER_OVERHEAT;
                    Location = $"Controller {controller.ID}, Swap Amplifier";
                    sbMessage.AppendLine($"Hozzle swap axis amplifier is overheating");
                }
            }

            EventMessage = sbMessage.ToString();
            Events &= ~DisableEvents;

            // Trigger Events
            ClassifyEventAndExecute(Events,
                () => { OnCriticalErrorEvent(new HseEventArgs(Events, Location, EventMessage)); },
                () => { OnNonCriticalErrorEvent(new HseEventArgs(Events, Location, EventMessage)); });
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

            group = (int)SwapAxis.PortId + 1;
            controller.DataLogger.ConfigureLogDataEntry(SwapAxis, "PosRef", false, 0, group, entryNum: 1);
            controller.DataLogger.ConfigureLogDataEntry(SwapAxis, "Pos", false, 0, group, entryNum: 2);
            controller.DataLogger.ConfigureLogDataEntry(SwapAxis, "dPosRef", false, 0, group, entryNum: 3);
            controller.DataLogger.ConfigureLogDataEntry(SwapAxis, "Vel", true, 3, group, entryNum: 4);
            controller.DataLogger.ConfigureLogDataEntry(SwapAxis, "MotorCurr", false, 0, group, entryNum: 5);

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

        private void Disconnect(bool disconnecting)
        {
            if (disconnecting)
            {
                Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
                //Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
            }

            _udpSocketController?.Stop(true);
            _blowerController?.Stop(true);
        }

        private string GetClearCoreMessage()
        {
            lock (_lock)
            {
                return _clearCoreMsg;
            }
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

        private void LoadUnloadAbort(Feeder canister, ToolHeadId thID)
        {
            UpdateCanisterState(canister, FeederState.Error);

            ToolHeads[(int)thID].Heater.SetTemp(UserSettings.ToolheadStandbyTemps[_currentToolhead.GetId()]);
            ToolHeads[(int)thID].Extruder.Stop();
        }

        private void UpdateCanisterState(Feeder canister, FeederState canState)
        {
            AutoFilamentFeederSettings.FeederStates[(int)canister] = canState;

            // serialize JSON directly to a file
            AutoFilamentFeederSettings.Save();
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

        #endregion Private

        #endregion Methods

        #region Nested

        /// <summary>
        /// Basic temperature control of the build volume. 
        /// </summary>
        public class BuildVolumeTemperatureController : MonitorControllerBase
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

            public BuildVolumeTemperatureController(Hse240 hse, TimeSpan period) : base(period)
            {
                _hse = hse ?? throw new Exception("Settings cannot be null");
                _state = ControlState.Off;
            }

            #endregion Constructor

            #region Methods

            protected override void StatePolling(int interval = 0)
            {
                try
                {
                    StateController();
                }
                catch (Exception ex) { }

                base.StatePolling((int)_hse.BuildVolumeBlowerSettings.ControlPeriod.TotalMilliseconds);
            }

            protected override void StateStopped()
            {
                _hse.SetAllBuildVolumeBlowerFans(int.MinValue);
                _state = ControlState.Unknown;
                _sw.Reset();

                base.StateStopped();
            }

            private void StateController()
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
                            Console.WriteLine($"Encountered an unhandled state {_state} in {nameof(BuildVolumeTemperatureController)}.");

                            break;
                        }
                }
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

        /// <summary>
        /// Controller to monitor udp socket for clearcore
        /// </summary>
        public class UdpSocketController : MonitorControllerBase
        {
            #region Members

            private EndPoint _anyEndPoint;
            private Socket _socket;
            private byte[] _buffer;
            private Hse240 _hse;

            public bool IsConnected => CheckConnection(_socket);
            #endregion Members

            #region Constructor

            public UdpSocketController(Hse240 hse, TimeSpan interval) : base(interval)
            {
                var endPoint = new IPEndPoint(IPAddress.Parse("172.1.1.100"), 8889);

                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                _socket.ReceiveTimeout = Math.Max(1, (int)(interval.TotalMilliseconds / 2.0));
                _hse = hse ?? throw new Exception($"HSE object cannot be null");
                _anyEndPoint = new IPEndPoint(IPAddress.Any, 0) as EndPoint;
                _buffer = new byte[50];

                if(!IsConnected)
                {
                    _socket.Bind(endPoint);
                }
            }

            #endregion Constructor

            #region Methods

            protected override void StatePolling(int interval = 0)
            {
                try
                {
                    if (_socket.IsBound)
                    {
                        HandleUdp();
                    }
                }
                catch (Exception ex) { }

                base.StatePolling(interval);
            }

            private void HandleUdp()
            {
                Array.Clear(_buffer, 0, _buffer.Length);

                var byteCount = _socket.ReceiveFrom(_buffer, ref _anyEndPoint);
                var message = Encoding.ASCII.GetString(_buffer, 0, byteCount);

                _hse._clearCoreMsg = message;

                switch (_hse._clearCoreMsg)
                {
                    case "Feeder1_ReadyState":
                        _hse.UpdateCanisterState(Feeder.ONE, FeederState.Preloaded);
                        break;

                    case "Feeder2_ReadyState":
                        _hse.UpdateCanisterState(Feeder.TWO, FeederState.Preloaded);
                        break;

                    case "Feeder3_ReadyState":
                        _hse.UpdateCanisterState(Feeder.THREE, FeederState.Preloaded);
                        break;

                    case "Feeder4_ReadyState":
                        _hse.UpdateCanisterState(Feeder.FOUR, FeederState.Preloaded);
                        break;

                    case "Feeder1_EmptyState":
                        _hse.UpdateCanisterState(Feeder.ONE, FeederState.NotLoaded);
                        break;

                    case "Feeder2_EmptyState":
                        _hse.UpdateCanisterState(Feeder.TWO, FeederState.NotLoaded);
                        break;

                    case "Feeder3_EmptyState":
                        _hse.UpdateCanisterState(Feeder.THREE, FeederState.NotLoaded);
                        break;

                    case "Feeder4_EmptyState":
                        _hse.UpdateCanisterState(Feeder.FOUR, FeederState.NotLoaded);
                        break;
                    case "Received Test":
                        Console.WriteLine("Recieved CC msg: " + message);
                        break;

                    default:
                        if(message.Contains("VERSION"))
                        {
                            string version = message.Split(',')[1];
                            _hse._clearCoreVersion = new Version(version);
                        }
                        //Console.WriteLine($"Recieved unhandled clearcore message: {_hse._clearCoreMsg}");
                        break;
                }
            }

            private static bool CheckConnection(Socket socket)
            {
                var isClosed = socket.Poll(1000, SelectMode.SelectRead);
                var data = socket.Available == 0;

                return socket.Connected || !(isClosed && data);
            }

            #endregion Methods
        }

        #endregion Nested
    }
}