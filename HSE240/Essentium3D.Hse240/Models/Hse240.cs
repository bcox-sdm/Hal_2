using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hse240.Data;
using Essentium3D.ModelLibrary;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Models;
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
using Essentium3D.Hse.Interfaces.Monitors;
using CommonNet6;
using Essentium3D.Hse.Models.Peripherals;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Settings.Peripherals;
using CommonNet6.Settings;
using Essentium3D.Hse240.Models.GCode;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Interfaces.Settings;
using CommonNet6.Interfaces;
using Essentium3D.SmartFeeder.Enums;
using Common.ErrorCodes;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240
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

        #region Events

        public static void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        #endregion Events

        #region Members

        protected string _axisFilePath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.AGITO_FOLDER}{FilePathCommon.AXES_FOLDER}";
        protected string LogDataFilePath = $"{FilePathCommon.ESSENTIUM_FOLDER}{FilePathCommon.LOG_DATA_FOLDER}";
        private string _featuresPath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.FEATURES_FOLDER}";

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
        private GeneralMonitor AlarmMonitor;

        private List<AxisAlarms> AxisAlarmsList;
        private AxisAlarms XAlarms;
        private AxisAlarms YAlarms;
        private AxisAlarms ZAlarms;
        private AxisAlarmsExtruder ExtruderAlarms;
        private AxisAlarmsHeater H0Alarms;
        private AxisAlarmsHeater H1Alarms;
        private AxisAlarms SwapAxisAlarms;

        #endregion Members

        #region Properties

        // HSE 240 Properties

        public ModelNames ModelName { get { return ModelNames.Controller0; } }

        public bool ToolHeadToggling => SwapAxis.SwapToolHeadList.Any(th => th.IsMoving);

        public bool ActiveToolHeadTrigger => SwapAxis.SwapToolHeadList[(int)CurrentToolHead.ID].TouchSensor.GetState().ToLogicalState();

        public bool zWasManuallyZeroed { get; set; }

        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;

        public override double DynamicZOffset
        {
            get => Z0.ConvertToUserUnits(Messenger101.GetRegister<int>(Registers240.Controller101.USER_Z_OFFSET) * (-1));
            set 
            {
                Messenger101.SetRegister<int>(Registers240.Controller101.USER_Z_OFFSET, (Z0.ConvertToCounts(value) * (-1)));
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T0ZOffset, new DoubleArgs() { D = value }));
            }
        }

        public TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }

        public bool IsSynchronized => true;

        public bool IsTouchActive => Messenger101.GetRegister<bool>((CurrentToolHead as HseToolheadBase).Reg_StartTouchRoutine.ToString());

        public bool IsTouchDone => Messenger101.GetRegister<bool>((CurrentToolHead as HseToolheadBase).Reg_TouchDone.ToString());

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

        public override bool IsPaused
        {
            get => Messenger101.GetRegister<bool>(Registers240.Controller101.IsPaused) && _axesPrintPositions.Count > 0;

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

        private const int PowerFailUniqueValue = 0x1122334;
        private bool _IsPowerFail = false;                          // Assume no power failure
        public bool IsPowerFail
        {
            get
            {
                int CurrentValue = Messenger101.GetRegister<int>(Registers240.Controller101.IsPowerFail);
                if (CurrentValue != PowerFailUniqueValue)
                {
                    _IsPowerFail = true;
                    Messenger101.SetRegister<int>(Registers240.Controller101.IsPowerFail, PowerFailUniqueValue);
                }
                return _IsPowerFail;
            }
        }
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
            Monitor = new GeneralMonitor(CommonEvents.MonitorAction);
            AlarmMonitor = new GeneralMonitor(CommonEvents.AlarmMonitorAction);
            HardwareDevices = DataManager.Instance.Peripherals;

            _eventSettingsCommon = EventSettingsCommon.Load($"{ConfigFilePath}{FileNames.EVENT_PARAMS}");
            _statusSettings = StatusSettings.Load($"{ConfigFilePath}{FileNames.STATUS_PARAMS}");

            MinUserProgramVersion = Versions.MinUp;
            MinFirmwareVersion = Versions.MinFw;

            List<Type> EventContainers = new List<Type>() { typeof(CommonEvents), typeof(AppEvents) };
            CommonEvents.InitializeEvents(typeof(AppEvents));

            Bridge = new gRPCEventBridge("Hse240", EventContainers, typeof(EventIDs));

            Build();
            ctSourceCanister = new CancellationTokenSource[SmartFeeder.NumberOfCanisters];
            MachineMaker.DoSoftInit();
        }

        #endregion Constructor

        #region Build Methods

        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.MESSENGER_101}");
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
            Controller101 = ControllerFactory.Instance.Create($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controllers = new List<Controller> { Controller101 };
        }

        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(Registers240.Controller101.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Registers240.Controller101.EXTRUDER_KVALUE_E0); // NOT VALID FOR 240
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

            //Configure ConversionUtilities
            ConversionUtilities.ConfigurePathUnitsConversion(X0.InitialConfiguration.UserUnitsDenominator / X0.InitialConfiguration.UserUnitsNumerator);
            ConversionUtilities.ConfigurePathUnitsConversion(Z0.InitialConfiguration.UserUnitsDenominator / Z0.InitialConfiguration.UserUnitsNumerator);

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
            Codes.Add("G0", G1);
            Codes.Add("G1", G1);
            Codes.Add("G12", G12);
            Codes.Add("G27", G27);
            // Create instances of machine specific mcode classes  
            Mcode107 M107 = new Mcode107(ToolHeads);


            // Add machine specific mcodes to dictionary
            Codes.Add("M107", M107);


            // Replace Gcodes
            Codes["M900"] = new Essentium3D.Hse240.Models.GCode.Mcode900();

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
            var settingsT0 = ToolheadT0Settings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_0}").Backup().Save();
            var settingsT1 = ToolheadT1Settings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}").Backup().Save();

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


            T0 = new Hse240AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis as Axis }, E0, H0, settingsT0);
            T0.Reg_StartTouchRoutine = new Register(Registers240.Controller101.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(Registers240.Controller101.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(Registers240.Controller101.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(Registers240.Controller101.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Registers240.Controller101.HOZZLE_CTE_DEN_T0);
            T0.Reg_RefTemp = new Register(Registers240.Controller101.HOZZLE_REF_TEMP_T0);


            T1 = new Hse240AgitoToolhead(new List<Axis> { X0, Y0, Z0, SwapAxis as Axis }, E0, H1, settingsT1);
            T1.Reg_StartTouchRoutine = new Register(Registers240.Controller101.START_TOUCH_ROUTINE_T1);
            T1.Reg_TouchDone = new Register(Registers240.Controller101.TOUCH_DONE_T1);
            T1.Reg_TouchSample = new Register(Registers240.Controller101.SAMPLE_T1);
            T1.Reg_HozzleCTE_Num = new Register(Registers240.Controller101.HOZZLE_CTE_NUM_T1);
            T1.Reg_HozzleCTE_Den = new Register(Registers240.Controller101.HOZZLE_CTE_DEN_T1);
            T1.Reg_RefTemp = new Register(Registers240.Controller101.HOZZLE_REF_TEMP_T1);


            // Aggregate PartFan to Toolhead
            T0.PartFan = HardwareDevices.Single<PwmFan2>();
            T1.PartFan = HardwareDevices.Single<PwmFan4>();

            SwapAxis.SwapToolHeadList[0].TouchSensor = (T0.TouchSensor as AgitoDigitalInput);
            SwapAxis.SwapToolHeadList[1].TouchSensor = (T1.TouchSensor as AgitoDigitalInput);

            ToolHeads = new List<IHsehead>();
            ToolHeads.Add(T0);
            ToolHeads.Add(T1);
        }


        public override void CreateParameters()
        {
            AgitoSettings = AgitoSettings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.AGITO_PARAMS}").Backup().Save();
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
            // Load Configuration 
            // Instantiate
            ToolHeadStatusList = new List<IToolStatus>();

            // create a monitor
            _statusMonitor = new AgitoMonitor(_messengers, _statusSettings.StatusRefreshPeriod);
            _statusMonitor.OnCycleEnded -= StatusMonitor_OnCycleEnded;
            _statusMonitor.OnCycleEnded += StatusMonitor_OnCycleEnded;

            _alarmsMonitor = new AgitoMonitor(_messengers, _eventSettingsCommon.EventRefreshPeriod);

            var controllerWareVersions = new Dictionary<ControllerWareVersions, Version>
            {
                {ControllerWareVersions.Firmware, MinFirmwareVersion },
                {ControllerWareVersions.UserProgram, MinUserProgramVersion }
            };

            // Controller Alarms
            for (int i = 0; i < Controllers.Count; i++)
            {
                var controllerAlarm = new Hse240ControllerAlarms(Common.Events.ModelNameConversions.Controller(i), Controllers[i], controllerWareVersions);

                ControllerAlarmList.Add(controllerAlarm);

                _alarmsMonitor.agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());

                // Axes Alarms
                AxisAlarms.EventSettings = EventSettings;

                XAlarms = new AxisAlarms(ModelNames.AxisX, X0, new AgitoStatusItem<int>(Controllers[i].Messenger, "ABoardTemp", x => x));
                YAlarms = new AxisAlarms(ModelNames.AxisY, Y0, new AgitoStatusItem<int>(Controllers[i].Messenger, "BBoardTemp", x => x));
                ZAlarms = new AxisAlarms(ModelNames.AxisZ, Z0, new AgitoStatusItem<int>(Controllers[i].Messenger, "CBoardTemp", x => x));
                ExtruderAlarms = new AxisAlarmsExtruder(ModelNames.Extruder, E0, new AgitoStatusItem<int>(Controllers[i].Messenger, "DBoardTemp", x => x));
                H0Alarms = new AxisAlarmsHeater(ModelNames.Heater0, H0, new AgitoStatusItem<int>(Controllers[i].Messenger, "EBoardTemp", x => x));
                H1Alarms = new AxisAlarmsHeater(ModelNames.Heater1, H1, new AgitoStatusItem<int>(Controllers[i].Messenger, "FBoardTemp", x => x));
                SwapAxisAlarms = new AxisAlarms(ModelNames.SwapAxis, SwapAxis as Axis, new AgitoStatusItem<int>(Controllers[i].Messenger, "GBoardTemp", x => x));

                AxisAlarmsList = new List<AxisAlarms>() { XAlarms, YAlarms, ZAlarms, ExtruderAlarms, H0Alarms, H1Alarms, SwapAxisAlarms };
                foreach (AxisAlarms ThisAxisStatus in AxisAlarmsList)
                {
                    _alarmsMonitor.agitoStatusItems.AddRange(ThisAxisStatus.CreateStatusList());
                    _alarmsMonitor.agitoStatusItems.Add(ThisAxisStatus.BoardTemp);
                }
            }

            // Toolhead status
            var toolHeadStatus = new Hse240ToolheadStatus(ToolHeads);

            ToolHeadStatusList.Add(toolHeadStatus);
            _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());

            // Toolhead Alarms
            //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
            var toolHeadAlarms = new Hse240ToolheadAlarms(ToolHeads, VacuumBedPWMSettings);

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

            BuildErrorSnapshot();
        }
        #endregion Build Methods

        #region Methods

        #region Protected

        protected override void StatusMonitor_OnCycleEnded()
        {
            if (_statusMonitor == null)
            {
                return;
            }

            //Reset Watchdog
            if(Controllers.All(c => IsConnected))
                Messenger101.SetRegister<int>(Registers240.Controller101.WATCHDOG_COUNTER, 0);

            // Check Connectivity

            var bvHeater1 = HardwareDevices.Single<OuterBedHeater>(); // Left RTD and left 3 heater bank
            var bvHeater2 = HardwareDevices.Single<InfraredHeater1>(); // Right RTD and right 3 heater bank
            var bvHeater3 = HardwareDevices.Single<InfraredHeater2>(); // Back RTD and back heater

            if (InterfaceConnected)
            {
                var toolStatus = ToolHeadStatusList[0] as Hse240ToolheadStatus;
                ControlHeatbreakFan(toolStatus.HTemperature.Value, toolStatus.H1Temperature.Value);
            }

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
                        ToolHeads[(int)requestSetParam.ToolheadId].PartFan.Enable = true;
                        ToolHeads[(int)requestSetParam.ToolheadId].PartFan.DutyCycle = (int)mcodeSetpoint;

                        Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                    }
                    else if (mCode.Key == 107)
                    {

                        ToolHeads[(int)requestSetParam.ToolheadId].PartFan.DutyCycle = 0;
                        ToolHeads[(int)requestSetParam.ToolheadId].PartFan.Enable = false;

                        Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                    }
                    else if (mCode.Key == 140 || mCode.Key == 141)
                    {
                        var maxHeaterTemp = 200;

                        mcodeSetpoint = mcodeSetpoint > maxHeaterTemp ? maxHeaterTemp : mcodeSetpoint;

                        if (mCode.Key == 140)
                        {
                            if (IOBoardConnected)
                            {
                                // Get bed heater object.
                                var bedHeater = HardwareDevices.Single<InnerBedHeater>();

                                // Set and enable commanded bed temp.
                                bedHeater.Setpoint = mcodeSetpoint;
                                bedHeater.Enable = true;

                            }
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
                            if (IOBoardConnected)
                            {
                                var bedHeater = HardwareDevices.Single<InnerBedHeater>();

                                bedHeater.Setpoint = mcodeSetpoint;
                                bedHeater.Enable = true;
                                // If we are above temp, write the request register flag back to 0, which unblocks the MCode. 
                                if (bedHeater.Temperature > mcodeSetpoint - maxDeviationFromSetTemp)
                                {
                                    Controller101.SetRegister<int>(mCodeSArgumentRequestRegister, 0);
                                }

                            }
                            else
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

                            // If we are above temp, write the request register flag back to 0, which unblocks the MCode. 
                            if (bvHeater1.Temperature > bvHeater1.Setpoint - maxDeviationFromSetTemp &&
                                bvHeater2.Temperature > bvHeater2.Setpoint - maxDeviationFromSetTemp &&
                                bvHeater3.Temperature > bvHeater3.Setpoint - maxDeviationFromSetTemp)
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
            controller.DataLogger.ConfigureLogDataEntry((ToolHeads[0].X as Axis), $"CNCAStatus", isArray: true, index: 9, group: group, 1);
            controller.DataLogger.ConfigureLogDataEntry((ToolHeads[0].X as Axis), $"{activeHeadReg.ArrayType}", isArray: true, activeHeadReg.Index, group, 2);
            controller.DataLogger.ConfigureLogDataEntry((ToolHeads[0].Z as Axis), $"PosBeforeMap", isArray: false, 0, group, 3);
            controller.DataLogger.ConfigureLogDataEntry((ToolHeads[0].Z as Axis), $"MapErrOffset", isArray: false, 0, group, 4);

            // controller.DataLogger.ConfigureLogDataEntry(SwapAxis, $"UserParam", isArray: true, index: 35, group: group, 2);
        }


        #endregion Protected

        #region Private

        private void Disconnect(bool disconnecting)
        {
            if (disconnecting)
            {
                Hardware.Data.DataManager.Instance.DisconnectPwmBoard();
                DisconnectIOBoard();
            }

            _statusMonitor.OnCycleEnded -= Monitor.DoMonitorActions;
            _alarmsMonitor.OnCycleEnded -= AlarmMonitor.DoMonitorActions;

            Thread.Sleep(_statusMonitor.RefreshTime);               // Allow last cycle to complete before disconnect

            SmartFeeder.Disconnect();
            _peripheralsMonitor?.Stop(true);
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
                throw new Exception($"{axisId} is not declared in product");
            return axis;
        }

        private void LoadUnloadAbort(int toolhead)
        {
            SmartFeeder.Stop(toolhead);
            SmartFeeder.Stop(toolhead + 1);

            ToolHeads[toolhead].Heater.Setpoint = (UserSettings.ToolheadStandbyTemps[CurrentToolHead.ID]);
            ToolHeads[toolhead].Extruder.Stop();
        }

        /// <summary>
        /// Subroutine to sample specific coordinate on the bed
        /// </summary>
        /// <param name="startXY"></param>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        private double SampleBedPoint(double[] startXY, int toolHead = -1)
        {
            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];

            ToolHeads[ActiveToolHeadId].Extruder.Disable();

            TopoEnable = TopoState.Disabled;
            _mre.Set();

            CurrentToolHead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);

            while (CurrentToolHead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            Logger.WriteDebug($"Switching to TOUCH MODE");
            SwapToolhead(ActiveToolHeadId, SwapToolheadMode.TOUCH_MODE);
            ToolHeads[ActiveToolHeadId].Extruder.Disable();
            Logger.WriteDebug($"Tool now in TOUCH MODE");

            // Keep nozzle at constant temp
            Logger.WriteDebug($"Tool heating up to reference temp");

            var refTemp = UserSettings.ToolheadStandbyTemps[toolHead];
            ToolHeads[ActiveToolHeadId].Heater.Setpoint = refTemp;
            ToolHeads[ActiveToolHeadId].Heater.Enable = true;

            while (Math.Abs(ToolHeads[ActiveToolHeadId].Heater.Temperature - ToolHeads[ActiveToolHeadId].Heater.Setpoint) > 10.0)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            // Open up negative position limit on Z axis during probe.
            CurrentToolHead.Z.SetPositionLimits(BedSettings.MinZ, CurrentToolHead.Z.MaxPositionLimit);

            CurrentToolHead.X.MoveAbsolute(position: startXY[0], speed: BedSettings.RoutineXYSpeed);
            CurrentToolHead.Y.MoveAbsolute(position: startXY[1], speed: BedSettings.RoutineXYSpeed);

            while (CurrentToolHead.X.IsInMotion || CurrentToolHead.Y.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    return double.NaN;
                }
            }

            Logger.WriteDebug($"Starting Touch Routine at ({startXY[0]},{startXY[1]})");
            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister((currentToolhead as HseToolheadBase).Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100);

            while (Controller101.GetRegister<bool>((CurrentToolHead as HseToolheadBase).Reg_StartTouchRoutine.ToString()))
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

            CurrentToolHead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);

            while (CurrentToolHead.Z.IsInMotion)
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

        #region Event Bridge
        public new string Describe(string Preface = "") { return Preface + typeof(Hse240).Name; }
        #endregion Event Bridge

        #region Machine Methods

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
        public override void Connect()
        {
            base.Connect();

            if (!InitializeSmartFeeder())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)SmartFeederErrorCodes.CONNECTION_FAILED, ModelNames.SmartFeeder, "Smart Feeder connection error"));
            if (!InitializeIOBoard())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION, ModelNames.Ioboard, "IO Board connection error"));
            if (!InitializePwmBoard())
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.COMMUNICATION, ModelNames.InterfaceBoard, "Interface Board connection error"));



            // This monitor uses architecture of MonitorClientBase
            // This monitor is useful to monitor devices at different rates
            _peripheralsMonitor.Start(true);


            // This monitors use architecture of GeneralMonitor
            // This monitor is used for Event Driven architecture
            _statusMonitor.OnCycleEnded -= Monitor.DoMonitorActions;
            _statusMonitor.OnCycleEnded += Monitor.DoMonitorActions;
            _alarmsMonitor.OnCycleEnded -= AlarmMonitor.DoMonitorActions;
            _alarmsMonitor.OnCycleEnded += AlarmMonitor.DoMonitorActions;

            TurnOnOffDryer1(true);
            ActiveToolHeadId = SwapAxis.ActiveHead;
            //TODO: Find a wayt to check if touch or print mode

            //Send Current Values 
            PushCurrentStatusEvent();

        }

        private void PushCurrentStatusEvent() {
            //Send all the data that the client need to start
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1ZOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[2] }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1XOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[0] }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1YOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[1] }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T0ZOffset, new DoubleArgs() { D = this.DynamicZOffset }));


            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.H0TargetTemperature, new DoubleArgs() { D = ToolHeads[0].Heater.Setpoint }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.H0Temperature, new DoubleArgs() { D = ToolHeads[0].Heater.Temperature }));
            CommonEvents.Processor.AddTask(new TaskEvent<Int2String2Args>(this, CommonEvents.MotorOn, new Int2String2Args() { I= (int)AxisID.H0,  I2 =  ToolHeads[0].Heater.Enable ? 1:0 }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.H1TargetTemperature, new DoubleArgs() { D = ToolHeads[1].Heater.Setpoint }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.H1Temperature, new DoubleArgs() { D = ToolHeads[1].Heater.Temperature }));
            CommonEvents.Processor.AddTask(new TaskEvent<Int2String2Args>(this, CommonEvents.MotorOn, new Int2String2Args() { I = (int)AxisID.H1, I2 = ToolHeads[1].Heater.Enable ? 1 : 0 }));


            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.ActiveToolHeadId, new IntArgs() { I = ActiveToolHeadId }));
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.ActiveToolHeadMode, new IntArgs() { I = (int)ActiveToolHeadMode }));
            
            var PwmFan2 = HardwareDevices.Single<PwmFan2>();
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.PwmFan2Enabled, new BoolArgs() { B= PwmFan2 .Enable}));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.PwmFan2DutyCycle, new DoubleArgs() { D = PwmFan2.DutyCycle }));

            var PwmFan4 = HardwareDevices.Single<PwmFan4>();
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.PwmFan4Enabled, new BoolArgs() { B = PwmFan4.Enable }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.PwmFan4DutyCycle, new DoubleArgs() { D = PwmFan4.DutyCycle }));

            var PwmFan1 = HardwareDevices.Single<PwmFan1>();
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.PwmFan1Enabled, new BoolArgs() { B = PwmFan1.Enable }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.PwmFan1DutyCycle, new DoubleArgs() { D = PwmFan1.DutyCycle }));

            var PwmFan3 = HardwareDevices.Single<PwmFan3>();
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.PwmFan3Enabled, new BoolArgs() { B = PwmFan3.Enable }));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.PwmFan3DutyCycle, new DoubleArgs() { D = PwmFan3.DutyCycle }));
        }

        public override void Disconnect()
        {
            base.Disconnect();

            Disconnect(true);
        }

        /// <summary>
        /// Download parameters to controllers and peripherals
        /// </summary>
        /// <returns></returns>
        public override bool DownloadConfigurations()
        {
            base.DownloadConfigurations();
            SetSwapAxisParameters();
            SetFilamentFeederParameters();
            SetVacuumBedParameters();

            return true;
        }

        public sealed override void Recover()
        {
            if (Controller101.UPManager.ProgStateAll != ProgStat.RUNNING)
            {
                Logger.WriteDebug("User Program Error Detected. Resetting User Program Error...");

                this.ResetControllerPrograms();
            }
            CloseSafetyRelay();
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
        }
        #endregion Machine Methods

        #region Calibration Methods
        /// <summary>
        /// Creates the full data set for bed mapping including row of padded zeros on the +Y end of map near the perge bucket.  
        /// As well as a second layer of zeros for decay, if chosen.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="bedMapData"></param>
        /// <param name="decayThirdDim"></param>
        /// <returns></returns>
        private List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true)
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


        public override void AbortCalibrationRoutine()
        {
            base.AbortCalibrationRoutine();

            // Reset position limits if aborted.
            SetDefaultLimits();

            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_T0, false);
            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_T1, false);
            Controller101.SetRegister(Registers240.Controller101.START_TOUCH_ROUTINE_CAL, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_X, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Y, false);
            Controller101.SetRegister(Registers240.Controller101.START_MAX_LIMIT_ROUTINE_Z, false);

        }


        /// <summary>
        /// Routine to sample using the <paramref name="toolHead"/> sensors or the calibration sensor depending of <paramref name="isCalibration"/>
        /// Reminder: Set appropriate Z min limit before using this routine
        /// </summary>
        /// <param name="toolHead"></param>
        /// <param name="isCalibration"></param>
        /// <returns></returns>
        public TouchRoutineResult StartTouchRoutine(CancellationToken canToken, int toolHead = -1, bool isCalibration = false)
        {
            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];
            var touchRoutine_Reg = isCalibration ? Registers240.Controller101.START_TOUCH_ROUTINE_CAL : (currentToolhead as HseToolheadBase).Reg_StartTouchRoutine.ToString();

            // Verify active touch sensor state before touch sequence starts
            if (SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState().ToLogicalState() && !SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].FlagLifted)
            {
                return TouchRoutineResult.SensorStuckError;
            }

            ToolHeads[ActiveToolHeadId].Extruder.Disable();

            // Enable swap axis to make sure the cam is rigid
            (SwapAxis as Axis).Enable();

            Logger.WriteInfo($"Starting {(isCalibration ? "Calibration" : "Toolhead" + currentToolhead.ID.ToString() + " Touch")} Routine");
            Z0.Enable();

            Controller101.SetRegister(Registers240.Controller101.FAST_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister(Registers240.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister(touchRoutine_Reg, true);
            Thread.Sleep(100);
            Logger.WriteInfo("Probing...");

            Task task = Task.Run(() =>
            {
                while (Controller101.GetRegister<bool>(touchRoutine_Reg))
                {
                    Task.Delay(100).Wait();
                }
                //var sensorState = isCalibration ? CalibrationSensor.GetState() : SwapAxis.SwapToolHeadList[(int)currentToolhead.ID].TouchSensor.GetState();
                //Logger.WriteInfo($"Sensor Value: {sensorState.ToLogicalState()}");
                Logger.WriteInfo("Probe Done");

            });


            if (!task.Wait((int)EventSettings.TimeOut_TouchSensor))
            {
                Logger.WriteInfo("Probe Timeout");
                return TouchRoutineResult.TimeoutError;
            }
            if (canToken.IsCancellationRequested)
            {
                // if we have the cancellation request while we are running the user program we go to stop and park when they end.
                StopAll();
                Park();
            }
            canToken.ThrowIfCancellationRequested();
            TriggerSourceType touchSource = GetCalibrationTouchSource();
            Logger.WriteInfo($" Source: {touchSource}");
            canToken.ThrowIfCancellationRequested();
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
                case TriggerSourceType.SOURCE_ZMIN | TriggerSourceType.SOURCE_T0:
                case TriggerSourceType.SOURCE_ZMIN | TriggerSourceType.SOURCE_T1:
                    return isCalibration ? TouchRoutineResult.Successful : TouchRoutineResult.LimitError;
                default:
                    return TouchRoutineResult.NotSuccessful;
            }

            return TouchRoutineResult.Successful;
        }

        public bool GetIsTouchActive(int toolHead = -1)
        {
            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];

            return Controller101.GetRegister<bool>((currentToolhead as HseToolheadBase).Reg_StartTouchRoutine.ToString());
        }

        public double GetCalibrationTouchSample(int toolHead = -1, bool isCalibration = false)
        {
            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];
            var touchSample = isCalibration ? Registers240.Controller101.SAMPLE_CAL : (currentToolhead as HseToolheadBase).Reg_TouchSample.ToString();

            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(touchSample));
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
        public void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            if (zWasManuallyZeroed)
            {
                Logger.WriteDebug("You must home before performing Find Z Zero because you manually zeroed the bed.");
                return;
            }

            _mre.Set();

            // Park before entering
            canToken.ThrowIfCancellationRequested();
            Park();
            ActiveToolHeadId = 0;
            canToken.ThrowIfCancellationRequested();
            SwapToolhead(ActiveToolHeadId, SwapToolheadMode.TOUCH_MODE);

            Logger.WriteDebug($"Tool now in touch mode");

            CurrentToolHead.X.Enable();
            CurrentToolHead.Y.Enable();
            CurrentToolHead.Z.Enable();

            Logger.WriteDebug($"X, Y, and Z motors enabled");

            // Heat hozzle to reference temp to account for thermal expansion
            double refTemp = UserSettings.ToolheadStandbyTemps[CurrentToolHead.ID];
            if (CalibrationTemp is not null)
            {
                refTemp = CalibrationTemp.Value;
            }
            canToken.ThrowIfCancellationRequested();
            this.EnableHeaterAndWaitTemperature(ActiveToolHeadId, refTemp);
            ToolHeads[ActiveToolHeadId].Extruder.Disable();


            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            Logger.WriteDebug($"Topo Disabled");
            canToken.ThrowIfCancellationRequested();
            // Open up negative position limit on Z axis during ABL.
            CurrentToolHead.Z.SetPositionLimits(BedSettings.MinZ, CurrentToolHead.Z.MaxPositionLimit);
            canToken.ThrowIfCancellationRequested();
            // Move to Z start postion
            CurrentToolHead.Z.MoveAbsolute(position: BedSettings.RoughTouchPosition[2], speed: UserSettings.ZSpeed);
            while (CurrentToolHead.Z.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return;
            }
            if (!_mre.WaitOne(100)) return;
            canToken.ThrowIfCancellationRequested();
            // Move to XY start postion
            CurrentToolHead.X.MoveAbsolute(position: BedSettings.RoughTouchPosition[0], speed: BedSettings.RoutineXYSpeed);
            CurrentToolHead.Y.MoveAbsolute(position: BedSettings.RoughTouchPosition[1], speed: BedSettings.RoutineXYSpeed);

            while (CurrentToolHead.X.IsInMotion || CurrentToolHead.Y.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return;
            }
            if (!_mre.WaitOne(100)) return;

            canToken.ThrowIfCancellationRequested();
            // Start touch routine and abort if it has failed
            var result = StartTouchRoutine(canToken, ActiveToolHeadId);
            canToken.ThrowIfCancellationRequested();
            if (CheckTouchSensorError(result, "Bed Home Rough Touch")) return;

            if (!_mre.WaitOne(100)) return;

            double sample = GetTouchSample(ActiveToolHeadId); // Trigger Distance is added to sample on GetTouchSample
            double printSurfaceOffset = sample + CurrentToolHead.Settings.ToolOffset;  // ToolOffset is distance from TouchMode to PrintMode

            if (Math.Abs(printSurfaceOffset) > BedSettings.MaxOffsetCompensationLimit)
            {
                string location = "Bed Home Rough Touch";
                string message = $"Rough Touch Error: Offset exceeds limit: Z1:{printSurfaceOffset:F2}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)CalibrationErrorCodes.OFFSET_EXCEED_LIMITS, ModelNames.Calibrations, message));

                // Restore position limits on Z axis before terminating execution
                CurrentToolHead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, CurrentToolHead.Z.MaxPositionLimit);
                return;
            }

            // Restore position limits on Z axis
            CurrentToolHead.Z.SetPositionLimits(Z0.InitialConfiguration.MinPositionLimit, CurrentToolHead.Z.MaxPositionLimit);

            // Verify new home position
            CurrentToolHead.Z.HomePosition -= printSurfaceOffset;

            if (Math.Abs(BedSettings.HomePositionNominal - CurrentToolHead.Z.HomePosition) > BedSettings.HomePositionTolerance)
            {
                CurrentToolHead.Z.HomePosition += printSurfaceOffset; // Restore previous home position before erroring out
                string message = $"Warning: Home position out of range: Z1, error from nominal= {Math.Abs(BedSettings.HomePositionNominal - CurrentToolHead.Z.HomePosition):F2}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)CalibrationErrorCodes.HOME_POSITION_OUT_OF_RANGE, ModelNames.Calibrations, message));
            }

            // Save new home position

            Z1 zSettings = Z1.Load($"{_axisFilePath}{FileNames.Z}");
            zSettings.HomePosition = CurrentToolHead.Z.HomePosition;
            zSettings.Save();
            canToken.ThrowIfCancellationRequested();
            // Apply the offset
            CurrentToolHead.Z.Disable();
            CurrentToolHead.Z.SetPosition(CurrentToolHead.Z.Position - printSurfaceOffset);
            CurrentToolHead.Z.Enable();

            // Set the ref temp for CTE in the user programs if this routine runs. 
            Controller101.SetRegister((CurrentToolHead as HseToolheadBase).Reg_RefTemp.ToString(), (int)refTemp);

            CurrentToolHead.Z.MoveAbsolute(BedSettings.SafeDistance, BedSettings.RoutineZSpeed);
            while (CurrentToolHead.Z.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100))
                {
                    if (StandByTemp is not null)
                    {
                        ToolHeads[ActiveToolHeadId].Heater.Setpoint = StandByTemp.Value;
                    }
                    return;
                }
            }
            if (StandByTemp is not null)
            {
                this.ToolHeads[ActiveToolHeadId].Heater.Setpoint = StandByTemp.Value;
            }
            if (!_mre.WaitOne(100)) return;
        }

        /// <summary>
        /// Bed map for given tool head in a grid based on config parameters.
        /// Routine details could be found here: https://essentium3d.atlassian.net/l/cp/DZ6FRic1
        /// </summary>
        /// <param name="toolHead"></param>
        public void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            _mre.Set();

            // Park before entering
            Park();

            var toolHead0 = (int)0;
            var toolHead1 = (int)1;

            var refTemp = UserSettings.ToolheadStandbyTemps[toolHead0];
            if (CalibrationTemp is not null)
            {
                refTemp = CalibrationTemp.Value;
            }
            // heat hozzle to reference temp to account for thermal expansion
            this.EnableHeaterAndWaitTemperature(toolHead0, refTemp);
            ToolHeads[toolHead0].Extruder.Disable();


            // Set X grid start parameter based on head
            var startX = (BedMapSettings as BedMapSettings).MappingGridStartX;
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
                AbortAll();
                string message = $"Bed Mapping: Number of points in map exceeds 500. Must be less than 500.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)CalibrationErrorCodes.NUM_POINTS_EXCEED_MAXIMUM, ModelNames.Calibrations, message));
                if (StandByTemp is not null)
                {
                    ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                }
                return;
            }

            this.SwapToolhead(0, SwapToolheadMode.TOUCH_MODE);

            TopoEnable = TopoEnable == TopoState.Disabled ? TopoState.Disabled : TopoState.DisableHead;

            MoveToPoint(startX, startY, BedMapSettings.SafeDistance, false);

            while (CurrentToolHead.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                {
                    canToken.ThrowIfCancellationRequested();
                    if (StandByTemp is not null)
                    {
                        ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                    }
                    return;
                }
            }
            if (!_mre.WaitOne(100))
            {
                if (StandByTemp is not null)
                {
                    ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                }
                return;
            }

            ToolHeads[toolHead0].Z.MoveAbsolute(BedMapSettings.SafeDistance, BedMapSettings.RoutineZSpeed);

            while (Z0.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (_mre.WaitOne(100) == false)
                {
                    if (StandByTemp is not null)
                    {
                        ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                    }
                    return;
                }

            }
            if (_mre.WaitOne(100) == false)
            {
                canToken.ThrowIfCancellationRequested();
                if (StandByTemp is not null)
                {
                    ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                }
                return;
            }


            var enableLog = (this.BedMapSettings as BedMapSettings).EnableDebugLogging;
            var prefix = $"BedMapRaw";
            Z0.MinPositionLimit = minZ; // Touch Routine stops in Reverse Limit + 500 counts
            // Start grid point aquisition.
            var gpResults = GridProbe(startCord: (startX, startY, startZ), increments: (xInc, yInc), nxn: (xN, yN), canToken, nSamples: 1
                                                    , toolHead: toolHead0,
                                                    dumpToCsv: enableLog, filenamePrefix: prefix, isBedMapping: true);

            // Move Z down to avoid collision with calibration sensor.
            ToolHeads[toolHead0].Z.MoveAbsolute(BedMapSettings.SafeDistance, BedMapSettings.RoutineZSpeed);
            while (Z0.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (_mre.WaitOne(100) == false)
                {
                    if (StandByTemp is not null)
                    {
                        ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                    }
                    return;
                }
            }
            if (_mre.WaitOne(100) == false)
            {
                if (StandByTemp is not null)
                {
                    ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                }
                return;
            }

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100))
                {
                    if (StandByTemp is not null)
                    {
                        ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                    }
                    return;
                }
            }

            if (!_mre.WaitOne(100))
            {
                if (StandByTemp is not null)
                {
                    ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
                }
                return;
            }

            // Reset position limits.
            SetDefaultLimits();

            if (!gpResults.Aborted)
            {
                /* // REMOVING AVERAGE METHOD
                // Calculate average of bed map Z samples
                var sampleCount = 0;
                var sampleSum = 0.0;

                for (var row = 0; row < gpResults.ProbeMatrix.RowCount; row++)
                {
                    for (var column = 0; column < gpResults.ProbeMatrix.ColumnCount; column++)
                    {
                        sampleSum += gpResults.ProbeMatrix[row, column];
                        sampleCount++;
                    }
                }

                var sampleAverage = sampleSum / sampleCount;
                log.Debug($"Map Offset = {sampleAverage}");
                */

                // Write out Bed Map results to json object
                var bmResultsT0 = new List<double[]>();
                var bmResultsT1 = new List<double[]>();
                var xVal = 0.0;
                var yVal = startY;

                // iterate on rows => Y axis
                for (var i = 0; i < gpResults.ProbeMatrix.RowCount; i++)
                {
                    xVal = startX;
                    // iterate on columns => X axis
                    for (var j = 0; j < gpResults.ProbeMatrix.ColumnCount; j++)
                    {
                        double sample = gpResults.ProbeMatrix[i, j] + ToolHeads[0].TriggerDistance + ToolHeads[0].Settings.ToolOffset;
                        // Sample should be inverted to compensate on Error Map
                        var tempPntT0 = new double[] { xVal, yVal, -sample };
                        bmResultsT0.Add(tempPntT0);
                        var tempPntT1 = new double[] { xVal + ToolHeads[toolHead1].Offsets[0], yVal + ToolHeads[toolHead1].Offsets[1], -sample }; // Offset[2] = ZOffset is added on Gcode Conversion
                        bmResultsT1.Add(tempPntT1);

                        xVal += xInc;
                    }

                    yVal += yInc;
                }

                BedMapResults.BedMapResultsT0 = bmResultsT0;
                BedMapResults.BedMapResultsT1 = bmResultsT1;

                (BedMapResults as BedMapResultSettings).Save();

                TopoDataWrite(toolHead0);
                TopoDataWrite(toolHead1);

                // Set the ref temp for CTE in the user programs if this routine runs. 
                Controller101.SetRegister((CurrentToolHead as HseToolheadBase).Reg_RefTemp.ToString(), (int)refTemp);
            }
            if (StandByTemp is not null)
            {
                ToolHeads[toolHead0].Heater.Setpoint = StandByTemp.Value;
            }
        }


        /// <summary>
        /// Reads bed map data from config file and writes to allocated memory on controller, if writeToErrMap is true it will directly write data to the err map too.
        /// </summary>
        private void TopoDataWrite(int toolHead = 0)
        {

            var ErrMapInptsXAxis = new ErrorMapInputs();
            var ErrMapInptsYAxis = new ErrorMapInputs();
            var ErrMapInptsZAxis = new ErrorMapInputs();

            // Deserialize Json to read any updated map values.
            var currentBedMapValues = BedMapResultSettings.Load((BedMapResults as BedMapResultSettings).File);

            var mapXStart = (BedMapSettings as BedMapSettings).MappingGridStartX + ToolHeads[toolHead].Offsets[0];
            var mapYStart = BedMapSettings.MappingGridStartY + ToolHeads[toolHead].Offsets[1];
            var mapZStart = ToolHeads[toolHead].Offsets[2];

            ErrMapInptsXAxis.PortID = (ToolHeads[toolHead].X as AgitoMainAxis).PortId;
            ErrMapInptsXAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsXAxis.StartPos = ToolHeads[toolHead].X.ConvertToCounts(mapXStart);
            ErrMapInptsXAxis.NumberOfRows = BedMapSettings.GridNxM[0];
            ErrMapInptsXAxis.Increment = ToolHeads[toolHead].X.ConvertToCounts(BedMapSettings.IncrementX);

            ErrMapInptsYAxis.PortID = (ToolHeads[toolHead].Y as AgitoMainAxis).PortId;
            ErrMapInptsYAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsYAxis.StartPos = ToolHeads[toolHead].Y.ConvertToCounts(mapYStart);
            ErrMapInptsYAxis.NumberOfRows = BedMapSettings.GridNxM[1];
            ErrMapInptsYAxis.Increment = ToolHeads[toolHead].Y.ConvertToCounts(BedMapSettings.IncrementY);

            ErrMapInptsZAxis.PortID = (ToolHeads[toolHead].Z as AgitoMainAxis).PortId;
            ErrMapInptsZAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsZAxis.StartPos = ToolHeads[toolHead].Z.ConvertToCounts(mapZStart); // Compensate starting from bed in touch with nozzle
            ErrMapInptsZAxis.NumberOfRows = 2;
            ErrMapInptsZAxis.Increment = ToolHeads[toolHead].Z.ConvertToCounts(BedMapSettings.ZTopoDisipationPosition);

            // This is to make room for the extra row of zeros. Unique solution for HSE 240
            ErrMapInptsYAxis.NumberOfRows++;

            // Get the count of the full data table. Used to offset data index for Zeros tables.
            int mapCount = ErrMapInptsXAxis.NumberOfRows * ErrMapInptsYAxis.NumberOfRows * ErrMapInptsZAxis.NumberOfRows;
            if (mapCount > 500)
            {
                AbortAll();
                string message = $"Topo Data Write: Number of points in map exceeds 500. Must be less than 500.";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)CalibrationErrorCodes.NUM_POINTS_EXCEED_MAXIMUM, ModelNames.Calibrations, message));
                return;
            }
            int Map0ZerosStartIndex = BedMapSettings.ErrMapStartIndexes[0] + mapCount;
            int Map1ZerosStartIndex = BedMapSettings.ErrMapStartIndexes[1] + mapCount;

            if (toolHead == 0)
            {
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_1, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_2, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP0_ENCODER_3, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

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
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_1, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_2, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller101.SetRegister(Registers240.Controller101.MAP1_ENCODER_3, (int)(CurrentToolHead.Z as AgitoMainAxis).ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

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
            int errMapZerosWriteState = (CurrentToolHead.Z as AgitoMainAxis).ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex, decayThirdDimension, forTopo);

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

            (CurrentToolHead.Z as AgitoMainAxis).ErrorMap.currentHead = toolHead;

            // Create the full data set including row of padded zeros on both ends of the table in the X direction. As well as a second layer of zeros for decay. 
            fullBedMapDataTable = CreateBedMapDataTable(ErrMapInptsXAxis, ErrMapInptsYAxis, bedMapGrid);

            // Send the grid values to the controller. 
            int errMapWriteState = (CurrentToolHead.Z as AgitoMainAxis).ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex, decayThirdDimension, forTopo);
            if (errMapWriteState == 0)
                Logger.WriteError("In Writing Error Map data table: Number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapWriteState == 1)
                Logger.WriteError("In Writing Error Map data table: All values for error map were not properly defined.");
            if (errMapWriteState == 2)
                Logger.WriteError("In Writing Error Map data table: Axis still in motion when trying to write parameters.");

        }


        /// <summary>
        /// Notes for entire routine are here:
        /// https://essentium3d.atlassian.net/l/cp/1V51uJeq
        /// </summary>
        /// <returns></returns>
        public (double, double, double) OffsetsAutoCalibrationRoutine(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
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
                canToken.ThrowIfCancellationRequested();
                Park();

                resultsDir = $"offcal{DateTime.Now:yyyy-MM-dd_HH-mm}";
                _totalHeadsCalibrating = 2;
                _currentProbeSample = 0;
                _currentHeadCalibrating = 0;
                OnRaiseCalibrationProgressUpdate();

                #endregion Setup

                #region T0 Calibration 
                canToken.ThrowIfCancellationRequested();
                // Move Z down to safe distance to avoid crashing
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, BedMapSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    canToken.ThrowIfCancellationRequested();
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }
                canToken.ThrowIfCancellationRequested();
                // Park Head in X&Y 
                Console.WriteLine("Parking Heads");
                CurrentToolHead.X.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], CurrentToolHead.ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish
                while (CurrentToolHead.IsInMotion)
                {
                    canToken.ThrowIfCancellationRequested();
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Preheat T0 to reference temp to account for thermal expansion
                double refTemp = UserSettings.ToolheadStandbyTemps[0];
                Console.WriteLine("Heating T0");
                if (CalibrationTemp is not null)
                {
                    refTemp = CalibrationTemp.Value;
                }
                this.EnableHeaterAndWaitTemperature(ActiveToolHeadId, refTemp);
                ToolHeads[0].Extruder.Disable();

                // Set T0 to touch mode 
                Console.WriteLine($"Setting T0 to TOUCH MODE");
                SwapToolhead(0, SwapToolheadMode.TOUCH_MODE);

                // Wait for T0 to reach temp
                while (Math.Abs(ToolHeads[0].Heater.Temperature - ToolHeads[0].Heater.Setpoint) > 10.0)
                {
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Run T0 XYZ Calibration
                Console.WriteLine("Starting ToolHeadFlatAutoCalibration for T0");
                (xT0, yT0, zT0) = OffsetSamplingRoutine(canToken, 0);
                if ((xT0, yT0, zT0) == (-1, -1, -1)) return (-1, -1, -1);
                Console.WriteLine($"Done Calibrating T0 {xT0} {yT0} {zT0}");

                // Disable T0 heater to avoid degredation of material
                ToolHeads[0].Heater.Enable = false;

                // Wait for T0 to cool before moving to T1
                if (!_mre.WaitOne(100))
                {
                    Logger.WriteError("Aborting");
                    return (-1, -1, -1);
                }

                #endregion T0 Calibration 

                #region T1 Calibration
                canToken.ThrowIfCancellationRequested();
                // Heat T1 to reference temp to account for thermal expansion
                Console.WriteLine("Heating T1");
                this.EnableHeaterAndWaitTemperature(1, refTemp);
                ToolHeads[1].Extruder.Disable();
                canToken.ThrowIfCancellationRequested();
                // Move down to safe Z distance
                Console.WriteLine($"Moving Z to safe distance of {CalibrationSettings.SafeDistance:F2}");
                CurrentToolHead.Z.MoveAbsolute(CalibrationSettings.SafeDistance, CalibrationSettings.RoutineZSpeed);

                // Wait for Z movement to finish
                while (CurrentToolHead.Z.IsInMotion)
                {
                    canToken.ThrowIfCancellationRequested();
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Set T1 to touch mode 
                Console.WriteLine($"Setting T1 to TOUCH MODE");
                SwapToolhead(1, SwapToolheadMode.TOUCH_MODE);

                // Wait for T1 to reach temp
                while (Math.Abs(ToolHeads[1].Heater.Temperature - ToolHeads[1].Heater.Setpoint) > 10.0)
                {
                    canToken.ThrowIfCancellationRequested();
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Run T1 XYZ Calibration.
                Console.WriteLine($"Starting ToolHeadFlatAutoCalibration for T1");
                (xT1, yT1, zT1) = OffsetSamplingRoutine(canToken, 1);
                if ((xT1, yT1, zT1) == (-1, -1, -1)) return (-1, -1, -1);
                Console.WriteLine($"Done Calibrating T1 {xT1} {yT1} {zT1}");

                // Disable T1 heater to avoid degredation of material.
                ToolHeads[1].Heater.Enable = false;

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
                    canToken.ThrowIfCancellationRequested();
                    if (!_mre.WaitOne(100)) return (-1, -1, -1);
                }

                // Park Head in X&Y
                Console.WriteLine("Routine over, parking head");
                CurrentToolHead.X.MoveAbsolute(ToolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.X], ToolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);
                CurrentToolHead.Y.MoveAbsolute(ToolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.Y], ToolHeads[1].ParkParameters[ParkOptions.G27_M125][(int)ParkArgs.XYSpeed]);

                // Wait for park X&Y movement to finish
                while (CurrentToolHead.IsInMotion)
                {
                    canToken.ThrowIfCancellationRequested();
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
                canToken.ThrowIfCancellationRequested();
                // Return offsets
                var T1Offsets = (xT1 - xT0, yT1 - yT0, zT1 - zT0);
                ToolHeads[1].Offsets = new[] { xT1 - xT0, yT1 - yT0, zT1 - zT0, 0 };  // Last 0 is for temperature offset
                SaveOffsets(T1Offsets);
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1ZOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[2] }));
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1XOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[0] }));
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1YOffset, new DoubleArgs() { D = ToolHeads[1].Offsets[1] }));
                //Update Centers
                SaveCalStartPoints(0, xT0, yT0);
                SaveCalStartPoints(1, xT1, yT1);

                // Set the ref temp for CTE in the user programs if this routine runs. 
                ToolHeads.ForEach(t =>
                {
                    Controller101.SetRegister((t as HseToolheadBase).Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.ID]);
                });

                if (StandByTemp is not null)
                {
                    ToolHeads[ActiveToolHeadId].Heater.Setpoint = StandByTemp.Value;
                }

                canToken.ThrowIfCancellationRequested();
                string _logPath = "c:\\Essentium\\LoggingData\\History\\";
                if (!Directory.Exists(_logPath))
                {
                    Directory.CreateDirectory(_logPath);
                }
                canToken.ThrowIfCancellationRequested();
                var fullName = Path.Combine(_logPath, "ToolheadOffset.csv");
                if (!File.Exists(fullName))
                {
                    File.WriteAllText(fullName, "TimeStamp(ms),X_Offset, Y_Offset, Z_Offset, T0_X, T0_Y, T1_X, T1_Y\n");

                }
                canToken.ThrowIfCancellationRequested();
                // avoid crashing the application because someone opened the file
                try
                {
                    using (StreamWriter streamWriter = File.AppendText(fullName))
                    {
                        streamWriter.WriteLine($"{DateTime.Now:MM-dd-HH-mm},{T1Offsets.Item1:0.000},{T1Offsets.Item2:0.000},{T1Offsets.Item3:0.000},{xT0:0.00},{yT0:0.00},{xT1:0.00}, {yT1:0.00}");
                    }
                }
                catch (Exception)
                {
                }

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
            var file = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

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
            var file = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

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
            var file = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_N(toolhead)}";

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
        public GridProbeResult GridProbe((double, double, double) startCord, (double, double) increments, (int, int) nxn, CancellationToken canToken, int nSamples = 1, int toolHead = -1, bool dumpToCsv = false, string filenamePrefix = "", bool isBedMapping = false)
        {

            #region Initialize variables
            (var startX, var startY, var startZ) = startCord;
            (var incX, var incY) = increments;
            (var numX, var numY) = nxn;

            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];
            var rawSamples = new List<(double, double, double, TriggerSourceType)>();
            var avgSamples = new List<(double, double, double, TriggerSourceType)>();
            var samples = new DenseMatrix(numY, numX);

            _mre.Set();

            var safeDistance = 0.00;
            var routineZSpeed = 0.00;
            var routineXYSpeed = 0.00;


            // progress monitoring
            var n = 0;
            _currentProbeSample = 0;
            _totalProbeSamples = numX * numY * nSamples;


            if (isBedMapping)
            {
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


            #endregion

            #region Move to start position X Y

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
                // Setup information variables to handle to WPF HMI
                /*
                BedMappingPoints.Edited = true;
                BedMappingPoints.Values.Clear();
                BedMappingResults.Values.Clear();

                //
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
                */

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
            #endregion

            #region Sample Grid

            OnRaiseCalibrationProgressUpdate();

            // Do X points slow
            for (int x = 0; x < numX; x++)
            {
                // Do Y points fast
                for (int y = 0; y < numY; y++)
                {
                    canToken.ThrowIfCancellationRequested();
                    currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                    while (currentToolhead.Z.IsInMotion && !canToken.IsCancellationRequested)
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
                        canToken.ThrowIfCancellationRequested();
                        n += 1;

                        _currentProbeSample = n;

                        OnRaiseCalibrationProgressUpdate();

                        Logger.WriteDebug($"Sample {n} of {numX * numY * nSamples}");

                        // Start touch routine and abort if it has failed
                        var result = StartTouchRoutine(canToken, toolHead, isCalibration: !isBedMapping);

                        if (CheckTouchSensorError(result, "Grid Probe"))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };


                        while (currentToolhead.Z.IsInMotion)
                        {
                            canToken.ThrowIfCancellationRequested();
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }

                        var sample = GetCalibrationTouchSample(toolHead, isCalibration: !isBedMapping);
                        source = GetCalibrationTouchSource();

                        Logger.WriteDebug($"Sample @ ({xc:F3} {yc:F3}): {sample:F3} type: {source}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add((xc, yc, sample, source));

                        // Store in samples array
                        if (x % 2 == 0)
                        {

                            samples[y, x] = sample;
                        }
                        else
                        {
                            samples[numY - y - 1, x] = sample;
                        }

                        // Wait for z motion to finish
                        while (currentToolhead.Z.IsInMotion)
                        {
                            canToken.ThrowIfCancellationRequested();
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }
                        canToken.ThrowIfCancellationRequested();
                        // Move back to start z position
                        currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                        // Wait for z motion to finish
                        while (currentToolhead.Z.IsInMotion)
                        {
                            canToken.ThrowIfCancellationRequested();
                            canToken.ThrowIfCancellationRequested();
                            if (!_mre.WaitOne(100))
                            {
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            }
                        }
                    }

                    // Update bed mapping monitoring variables
                    if (isBedMapping)
                    {
                        BedMappingResults.Values.Add(new Point3D()
                        {
                            X = xc,
                            Y = yc,
                            Z = rawSamples.Last().Item3
                        });

                        //BedMappingPoints.Values.First(p => p.X == xc && p.Y == yc).Sample = true;
                    }

                    avgSamples.Add((currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples, source));
                    canToken.ThrowIfCancellationRequested();
                    // Don't shift on last point
                    if (y < numY - 1)
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE, incY, routineXYSpeed);
                    }

                    // wait for travel to finish
                    while (currentToolhead.IsInMotion)
                    {
                        canToken.ThrowIfCancellationRequested();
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

            #endregion

            #region Report results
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

            #endregion

            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = false };
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) OffsetSamplingRoutine(CancellationToken canToken, int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            var startX = (ToolHeads[useToolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[0];
            var startY = (ToolHeads[useToolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[1];
            var startZ = (ToolHeads[useToolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[2];
            var inc = CalibrationSettings.FlatIncrement;
            var n = CalibrationSettings.FlatNumberOfPoints;
            var minZ = CalibrationSettings.MinZ;
            var buttonDiameter = CalibrationSettings.FlatButtonDiameter;

            return OffsetSamplingRoutine((startX, startY, startZ), inc, n, canToken, buttonDiameter, minZ, toolHead);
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
        public (double, double, double) OffsetSamplingRoutine((double, double, double) startCord, double increment, int n, CancellationToken canToken, double buttonDiameter, double minZ = -1, int toolHead = -1)
        {
            #region Setup

            (double startX, double startY, double startZ) = startCord;

            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];

            // Move XY to default button center
            Console.WriteLine($"Moving to center of button");
            currentToolhead.X.MoveAbsolute(startX, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationSettings.RoutineXYSpeed);

            // Wait for XY move to finish
            while (currentToolhead.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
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
            canToken.ThrowIfCancellationRequested();
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.TOUCH_MODE);

            #endregion Setup

            #region Find Z Grid Probe Start

            CalibrationMinZ = 0; // Prevent Z axis from moving up to far

            // Start calibration touch routine and abort if it has failed
            canToken.ThrowIfCancellationRequested();
            var touchResult = StartTouchRoutine(canToken, isCalibration: true);
            if (CheckTouchSensorError(touchResult, "Sensor Start Position is not correct")) return (-1, -1, -1);

            while (currentToolhead.Z.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            Console.WriteLine("Sensor Start Position Validated");

            double touchSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
            TriggerSourceType touchSource = GetCalibrationTouchSource();  // Opposite tool head trigger is always pressed, so touch source records that. 

            // Find Z probe start position
            double probeStart;
            canToken.ThrowIfCancellationRequested();
            if (touchSource.HasFlag(TriggerSourceType.SOURCE_CALIBRATION))
            {
                probeStart = Math.Round(touchSample + CalibrationSettings.ProbeDistance, 1);
                Logger.WriteInfo($"Z Probe Start Position = Sample : {touchSample} + ProbeDistance : {CalibrationSettings.ProbeDistance} = {probeStart}");
            }
            else
            {
                Park();
                AbortAll();
                string message = $"Offset Sampling Routine, Incorrect Start Position: Source: {touchSource}";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)CalibrationErrorCodes.CAL_SENSOR_START_POSITION, ModelNames.Calibrations, message));
                Z0.MinPositionLimit = Z0.InitialConfiguration.MinPositionLimit;
                return (-1, -1, -1);
            }

            #endregion Find Z Grid Probe Start

            #region Find XY Calibration Button Center

            Console.WriteLine($"Start XY probing");

            // Update MinZ to avoid angled hozzle contact
            CalibrationMinZ = Math.Round(touchSample - CalibrationSettings.ButtonHeight, 2);

            Logger.WriteInfo($"MinZ = Sample : {touchSample} - ButtonHeight : {CalibrationSettings.ButtonHeight} = {CalibrationMinZ}");
            canToken.ThrowIfCancellationRequested();
            // X linear probe
            List<(double, double, double, TriggerSourceType)> xResult = GridProbe((startX - buttonDiameter, startY, probeStart), (increment, 0), (n, 1), canToken, 1, toolHead, true, "X").ProbeList;
            if (!_mre.WaitOne(100)) return (-1, -1, -1);

            // Y linear probe
            List<(double, double, double, TriggerSourceType)> yResult = GridProbe((startX, startY - buttonDiameter, probeStart), (0, increment), (1, n), canToken, 1, toolHead, true, "Y").ProbeList;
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
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Set current tool head to print mode
            Console.WriteLine($"Setting tool to PRINT MODE");
            SwapToolhead(currentToolhead.ID, SwapToolheadMode.PRINT_MODE);

            // Move XY to calibrated button center
            canToken.ThrowIfCancellationRequested();
            Console.WriteLine($"Moving XY to calibrated button center");
            currentToolhead.X.MoveAbsolute(xButtonCenter, CalibrationSettings.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(yButtonCenter, CalibrationSettings.RoutineXYSpeed);

            // Wait for XY move to finish
            while (currentToolhead.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            // Start calibration touch routine and abort if it has failed
            var printResult = StartTouchRoutine(canToken, toolHead, isCalibration: true);
            canToken.ThrowIfCancellationRequested();
            if (CheckTouchSensorError(printResult, "Offset Sampling Routine")) return (-1, -1, -1);

            while (currentToolhead.Z.IsInMotion)
            {
                canToken.ThrowIfCancellationRequested();
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

            Console.WriteLine("Done");

            double printSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
            double zProbeHeight = printSample;
            TriggerSourceType printSource = GetCalibrationTouchSource();

            // Move Z down to start
            Console.WriteLine($"Moving Z to start position {startZ:F2}");
            CurrentToolHead.Z.MoveAbsolute(startZ, CalibrationSettings.RoutineZSpeed);

            // Wait for Z move to finish
            while (CurrentToolHead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return (-1, -1, -1);
            }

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

            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];

            // Heat hozzle to reference temperature
            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");
            currentToolhead.Heater.Setpoint = UserSettings.ToolheadStandbyTemps[currentToolhead.ID];
            currentToolhead.Heater.Enable = true;

            // Wait for hozzle to heat up
            while (Math.Abs(currentToolhead.Heater.Temperature - currentToolhead.Heater.Setpoint) > 10.0)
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
            var result = StartTouchRoutine(new CancellationTokenSource().Token, toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Trigger Distance Calibration, XYZ Sensor Touch in Print Mode")) return false;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double printModeProbeSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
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
            result = StartTouchRoutine(new CancellationTokenSource().Token, toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Trigger Distance Calibration, XYZ Sensor Touch in Touch Mode")) return false;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100)) return false;
            }

            Console.WriteLine("Done");
            Thread.Sleep(50);

            double touchModeProbeSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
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
                string message = $"Trigger Distance Calibration, Touch sensor T{currentToolhead.ID} is stuck";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)CalibrationErrorCodes.TOUCH_SENSOR_STUCK, ModelNames.Calibrations, message));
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
            result = StartTouchRoutine(new CancellationTokenSource().Token, toolHead, isCalibration: true);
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
                string message = $"Trigger Distance Calibration, Touch sensor T{currentToolhead.ID} is stuck";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)CalibrationErrorCodes.TOUCH_SENSOR_STUCK, ModelNames.Calibrations, message));
                return false;
            }

            double touchModeFlagUpProbeSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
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

            var currentToolhead = toolHead < 0 ? CurrentToolHead : ToolHeads[toolHead];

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
            while (ToolHeads.Any(t => t.IsInMotion))
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            // heat hozzle to reference temp to account for thermal expansion
            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");
            currentToolhead.Heater.Setpoint = (UserSettings.ToolheadStandbyTemps[currentToolhead.ID]);
            currentToolhead.Heater.Enable = true;

            // wait for hozzle heat up or cool down
            while (Math.Abs(currentToolhead.Heater.Temperature - currentToolhead.Heater.Setpoint) > 10.0)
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
            var result = StartTouchRoutine(new CancellationTokenSource().Token, toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Lock Distance Calibration"))
                return double.NaN;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double printModeSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
            TriggerSourceType source_PrintMode = GetCalibrationTouchSource();

            CurrentToolHead.TriggerDistance = 0;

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
            result = StartTouchRoutine(new CancellationTokenSource().Token, toolHead, isCalibration: true);
            if (CheckTouchSensorError(result, "Lock Distance Calibration"))
                return double.NaN;

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mre.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double touchModeSample = GetCalibrationTouchSample(toolHead, isCalibration: true);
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

            while (ToolHeads.Any(t => t.IsInMotion))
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
                _toolHead = CurrentToolHead.ID == 0 ? 0 : 1;

            var startX = (ToolHeads[_toolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[0];
            var startY = (ToolHeads[_toolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[1];
            var startZ = (ToolHeads[_toolHead].Settings as IHseToolheadSettings).CalibrationStartPoints[2];

            return TriggerDistanceCalibration((startX, startY, startZ), CalibrationSettings.MinZ, _toolHead);
        }

        public double LockDistanceCalibration(int toolHead = -1)
        {
            var _toolHead = toolHead;

            if (_toolHead < 0)
                _toolHead = CurrentToolHead.ID == 0 ? 0 : 1;

            var settings = (ToolHeads[_toolHead].Settings as IHseToolheadSettings);

            var startX = settings.CalibrationStartPoints[0];
            var startY = settings.CalibrationStartPoints[1];
            var startZ = settings.CalibrationStartPoints[2];

            return LockDistanceCalibration((startX, startY, startZ), CalibrationSettings.MinZ, _toolHead);
        }

        public void SaveOffsets((double, double, double) offsets)
        {
            var file = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}";
            var settings = ToolheadT1Settings.Load(file);

            settings.Offsets = new double[] { offsets.Item1, offsets.Item2, offsets.Item3, settings.Offsets[3] };
            settings.Save();
        }

        public void ReloadOffsets()
        {
            var settings = ToolheadT1Settings.Load($"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FileNames.TOOLHEAD_1}");

            ToolHeads[1].Offsets = settings.Offsets;
        }

        public void SaveCalStartPoints(int toolhead, double x, double y)
        {

            switch (toolhead)
            {
                case 0:
                    var file0 = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{(FileNames.TOOLHEAD_0)}";
                    var settings0 = ToolheadT0Settings.Load(file0);
                    settings0.CalibrationStartPoints[0] = x;
                    settings0.CalibrationStartPoints[1] = y;
                    settings0.Save();
                    break;
                case 1:
                    var file1 = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{(FileNames.TOOLHEAD_1)}";
                    var settings1 = ToolheadT1Settings.Load(file1);
                    settings1.CalibrationStartPoints[0] = x;
                    settings1.CalibrationStartPoints[1] = y;
                    settings1.Save();
                    break;
                default:
                    break;
            }
        }

        #endregion Calibration Methods

        #region Monitoring
        public override void StartStatusMonitor()
        {
            base.StartStatusMonitor();
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_COUNTER, 0);
            Messenger101.SetRegister(Registers240.Controller101.WATCHDOG_ALARM, 0);
        }
        public override void StopStatusMonitor()
        {
            Disconnect(false);

            base.StopStatusMonitor();
        }

        public override void BuildErrorSnapshot()
        {

            AgitoDigitalInput hozzleSafety_T1 = ToolHeads[1].HozzleSafetyStatus as AgitoDigitalInput;
            // Add Dexhead Items
            var dexHeadList = new List<IStatusItem<int>>()
            {
                new AgitoStatusItem<int>(ToolHeads[1].Heater as Axis, "ConFlt", x => x)       {Name = "H1_ConFlt"}  ,
                new AgitoStatusItem<int>(ToolHeads[1].Heater as Axis, "HWProtectBits", x => x){Name = "H1_HWProtectBits"}  ,
                new AgitoStatusItem<int>(ToolHeads[1].Heater as Axis, "StatReg", x => x)      {Name = "H1_StatReg"}  ,
                new AgitoStatusItem<int>(ToolHeads[1].Heater as Axis, "CIStatus[1]", x => x)  {Name = "H1_CIStatus[1]" }  ,

                new AgitoStatusItem<int>(hozzleSafety_T1.IOSource, "DInPort", x => (x & (1 << hozzleSafety_T1.InputNum - 1)) != 0 ? 1 : 0)
                { 
                    Name = "H1_SafetyRelay"
                },

                new AgitoStatusItem<int>(Messenger101, (T1.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x ){ Name = "H1_Temperature"},
                new AgitoStatusItem<int>(Messenger101, (T1.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x ){ Name = "H1_Setpoint"},
                new AgitoStatusItem<int>(T1.Heater as AgitoHeater, "MotorOn", x => x){ Name = "H1_Enabled"},

                new AgitoStatusItem<int>(SwapAxis as Axis, "ConFlt", x => x)            {Name = "Swap_ConFlt"}  ,
                new AgitoStatusItem<int>(SwapAxis as Axis, "HWProtectBits", x => x)     {Name = "Swap_HWProtectBits"}  ,
                new AgitoStatusItem<int>(SwapAxis as Axis, "StatReg", x => x)           {Name = "Swap_StatReg"}  ,
                new AgitoStatusItem<int>(SwapAxis as Axis, "CIStatus[1]", x => x)       {Name = "Swap_CIStatus[1]" }  ,
                new AgitoStatusItem<int>(SwapAxis as Axis, "MotionReason", x => x)      {Name = "Swap_MotionReason" }  ,

                new AgitoStatusItem<int>(SwapAxis as Axis, (SwapAxis as SwapAxis).ActiveHead_Reg.Mnemonic, x=> x){ Name = "ActiveTool"}
            };

            _agitoSnapshotItems.AddRange(dexHeadList);

            // Add Peripherals Items
            var vacuumBedPressure = PressureSensor as AgitoAnalogInput;
            var touchT0 = T0.TouchSensor as AgitoDigitalInput;
            var touchT1 = T1.TouchSensor as AgitoDigitalInput;

            var Peripherals = new List<IStatusItem<int>>()
            {
                new AgitoStatusItem<int>(vacuumBedPressure.Axis, $"AInPort[{vacuumBedPressure.Channel}]", x => x){ Name = "VacuumPressure"},
                new AgitoStatusItem<int>(touchT0.IOSource, "DInPort", x => (x & (1 << touchT0.InputNum - 1)) != 0 ? 1 : 0){Name = "TouchT0" },
                new AgitoStatusItem<int>(touchT1.IOSource, "DInPort", x => (x & (1 << touchT1.InputNum - 1)) != 0 ? 1 : 0){Name = "TouchT1" },
            };

            _agitoSnapshotItems.AddRange(Peripherals);

            base.BuildErrorSnapshot();
        }

        #endregion Monitoring

        #region Print CNC Methods
        public override void StartCNC()
        {
            SwapToolhead(CurrentToolHead.ID, SwapToolheadMode.PRINT_MODE);

            IsPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer?.Close();
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, ToolHeads.ToList<IToolhead>(), CncSettings, Codes);


            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            var canFill = FillBuffer(CncSettings.ComputerBufferSize);
            /* if (!canFill) {
                 return; 
             }
            */
            Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");

            ToolHeads.ForEach(t => (t.Extruder as Axis).RptWait = SwapAxis.DitherWait);

            Controller101.CNCA.Start();
        }

        public void StopCNC()
        {
            base.StopCNC();

        }
        public void CloseStream()
        {
            _gcodeSegmentStreamer?.Close();

        }
        public void AbortCNC()
        {

            Controller101.CNCA.Abort();
        }

        public override void RestartCNC()
        {

            if (CurrentToolHead.ID != activeToolHeadOnPause)
            {
                SwapToolhead(activeToolHeadOnPause, SwapToolheadMode.PRINT_MODE);
            }

            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            ToolHeads.ForEach(t => t.Extruder.Enable());
            Controller101.CNCA.Start();

            foreach (HseToolheadBase t in ToolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public void PopPrintState()
        {
            double parkZSpeed = ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed];

            double parkZRelativeMove = ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z] < 5.0 ? 5.0 : ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z];

            ToolHeads[0].Z.MoveRelative(Directions.POSITIVE, parkZRelativeMove, parkZSpeed);

            SpinWait.SpinUntil(() => !ToolHeads[0].Z.IsInMotion, 10 * 1000);

            // Do XY motions first
            foreach (HseToolheadBase t in ToolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t.Heater.Setpoint = hSet;

                // Move
                if (t.ID == 0)
                {
                    t.X.MoveAbsolute(xPos, XYSpeed);
                    t.Y.MoveAbsolute(yPos, XYSpeed);
                }
                Logger.WriteInfo($"Loaded {t.ID}: X{xPos} Y{yPos}  H{hSet}");
            }


            // Wait for everything
            foreach (HseToolheadBase t in ToolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.ID), 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        private int activeToolHeadOnPause;
        public void PushPrintState()
        {
            activeToolHeadOnPause = CurrentToolHead.ID;
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (Hse240AgitoToolhead t in ToolHeads)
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
        #endregion Print CNC Methods

        #region Main Axes
        public async Task HomeAxis(List<AxisId> axisList)
        {
            foreach (AxisId axisId in axisList)
            {
                foreach (var axis in MainAxes)
                {
                    if (axis.ID == axisId)
                    {
                        axis.Home();
                    }
                }
            }

            await Task.Run(() => {
                while (AxisOnMotion(axisList))
                {
                    Task.Delay(1000);
                }
            });
        }

        public bool AxisOnMotion(List<AxisId> axisList)
        {

            foreach (AxisId axisId in axisList)
            {
                foreach (var axis in MainAxes)
                {
                    if (axis.ID == axisId)
                    {
                        if (axis.IsInMotion)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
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
            ToolHeads.ForEach(t => t.Heater.Enable = false);

            Logger.WriteDebug("Home Successful");
            Park();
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

        private IMainAxis GetTOAxisByAxisId(AxisId id)
        {
            switch (id)
            {
                case AxisId.X0:
                    return ToolHeads[0].X;
                case AxisId.Y0:
                    return ToolHeads[0].Y;
                case AxisId.Z1:
                    return ToolHeads[0].Z;
            }
            return null;
        }

        public async Task JogDistance(AxisId id, Directions direction, double distance)
        {
            var axis = GetTOAxisByAxisId(id);
            double speed;
            speed = XYSpeed;

            switch (id)
            {
                case AxisId.X0:
                case AxisId.Y0:
                case AxisId.X1:
                case AxisId.Y1:
                    speed = XYSpeed;
                    break;
                case AxisId.E0:
                case AxisId.E1:
                    speed = ESpeed;
                    break;
                case AxisId.Z1:
                    speed = ZSpeed;
                    break;
                default:
                    distance = 0;
                    speed = 0;
                    break;
            }

            axis.MoveRelative(direction, distance, speed);

            await Task.Run(() =>
            {
                while (axis.IsInMotion)
                {
                    Task.Delay(1000);
                }
            });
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

        #endregion Main Axes

        #region Axis Data Logging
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
                "CNC_SegmentID", "ActiveHead", "Z_BeforeMap", "Z_Offset"};

            LoggerHeader loggerHeader = new LoggerHeader
            {
                Version = new Version("1.1.0"),  // <---- CHANGE HERE 
                ProductModel = $"HSE 240",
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

        #endregion Axis Data Logging

        #region Dex Head Methods

        public override string ReportExtruderRegisters(AgitoExtruder extruder)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ReportExtruderRegisters(extruder));
            sb.Append($"prevCNCVel: {Controller101.GetRegister<int>(Registers240.Controller101.PREVIOUS_CNC_VELOCITY_E0)}");
            return sb.ToString();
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

        public void SwapToolhead(int toolHeadID, SwapToolheadMode mode)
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
            ActiveToolHeadMode = mode;
            while (ToolHeadToggling)
            {
                Thread.Sleep(1000);
                Logger.WriteDebug("Waiting for swap to finish.");
            }
            CurrentToolHead.Extruder.Stop();
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.ActiveToolHeadId, new IntArgs() { I = ActiveToolHeadId }));
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.ActiveToolHeadMode, new IntArgs() { I = (int)mode }));

            Logger.WriteDebug("Tool Swap Complete!");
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

        public void StartDither()
        {
            (SwapAxis as SwapAxis).StartDither();
        }

        public void StopDither()
        {
            CurrentToolHead.Extruder.Stop();
        }
        #endregion Dex Head Methods

        #endregion Methods

    }
}
