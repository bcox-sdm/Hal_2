using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase
    {
        protected string axisFilePath = $"{HSEFilePaths280.CONFIG_BASE_PATH}{HSEFilePaths280.CONFIG_FOLDER}{HSEFilePaths280.AGITO_FOLDER}{HSEFilePaths280.AXES_FOLDER}";
        private string featuresPath = $"{HSEFilePaths280.CONFIG_BASE_PATH}{HSEFilePaths280.CONFIG_FOLDER}{HSEFilePaths280.FEATURES_FOLDER}";
        protected string DryerFanSettingsPath = $"{HSEFilePaths280.CONFIG_BASE_PATH}{HSEFilePaths280.CONFIG_FOLDER}";
        public override string ConfigFilePath => $"{HSEFilePaths280.CONFIG_BASE_PATH}{HSEFilePaths280.CONFIG_FOLDER}";
        protected string LogDataFilePath = $"{HSEFilePaths280.ESSENTIUM_FOLDER}{HSEFilePaths280.LOG_DATA_FOLDER}";

        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.MESSENGER_101}");
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            Messenger103 = MessagingFactory.Instance.Create($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.MESSENGER_103}");
            Messenger103.MessageErrorEvent += Messenger103_MessageErrorEvent;

            _messengers = new List<Messenger> { Messenger101, Messenger103 };
        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public override void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.X0}", Messenger101); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.Y0}", Messenger101); //Y xml configuration file
            Z0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.Z1}", Messenger101); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.E0}", Messenger101); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.Z2}", Messenger103); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.Z3}", Messenger103); //Z3 xml configuration file

            // Messenger101 is the CNC messenger
            // Messenger103 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames280.H0}", Messenger103, Messenger101); //H xml configuration file
        }

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public override void CreateAxesList()
        {
            Controller101Axes = new List<Axis> { X0, Y0, Z0, E0 };
            Controller103Axes = new List<Axis> { Z2, Z3, H0 };

            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z0 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<AgitoHeater> { H0 };
            Extruders = new List<AgitoExtruder> { E0 };
        }

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public override void CreateControllers()
        {
            Controller101 = ControllerFactory.Instance.Create($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controller103 = ControllerFactory.Instance.Create($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.CONTROLLER_103}", Controller103Axes, Messenger103);
            Controllers = new List<Controller> { Controller101, Controller103 };
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_KVALUE_E0);
            E0.CncMotionMode = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Controller101_Registers280_DEPRICATED.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(Controller101_Registers280_DEPRICATED.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();

            H0.Reg_AboveTemperature = new Register(Controller101_Registers280_DEPRICATED.ABOVE_TEMPERATURE_H0);
            H0.Reg_MaxLimit = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_MAX_LIMIT_H0);
            H0.Reg_MinLimit = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_MIN_LIMIT_H0);
            H0.Reg_Temperature = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_H0);
            H0.Reg_TemperatureReference = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_REFERENCE_H0);
            H0.Reg_Kp = new Register(Controller103_Registers280_DEPRICATED.KP_H0);
            H0.Reg_Ki = new Register(Controller103_Registers280_DEPRICATED.KI_H0);
            H0.Reg_Kd = new Register(Controller103_Registers280_DEPRICATED.KD_H0);
            H0.Reg_FFW = new Register(Controller103_Registers280_DEPRICATED.FEED_FORWARD_COMPENSATION_H0);
            H0.Reg_TemperatureSetFlag = new Register(Controller101_Registers280_DEPRICATED.TEMPERATURE_SET_FLAG_H0);
            H0.SetRegisters();

            //Initialize CNC Axes
            Controller101.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };
            Controller101.CNCB.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public override void CreateToolHead()
        {
            T0 = ToolheadFactory.Instance.Create(new List<Axis> { X0, Y0, Z0 }, E0, H0, $"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.TOOLHEAD_0}");
            _toolHeads.Add(T0);
            T0._partFan = new SlowPWM(Messenger101,
                                new Register(Controller101_Registers280_DEPRICATED.PART_FAN_T0_ENABLE),
                                new Register(Controller101_Registers280_DEPRICATED.PART_FAN_T0_DUTY));
            T0.Reg_StartTouchRoutine = new Register(Controller101_Registers280_DEPRICATED.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(Controller101_Registers280_DEPRICATED.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(Controller101_Registers280_DEPRICATED.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(Controller101_Registers280_DEPRICATED.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Controller101_Registers280_DEPRICATED.HOZZLE_CTE_DEN_T0);

            _enableDynamicJogLimits = new Register(Controller101_Registers280_DEPRICATED.ENABLE_DYNAMIC_JOG_LIMITS);
            _safeToolHeadDistance = new Register(Controller101_Registers280_DEPRICATED.SAFE_TOOLHEAD_DISTANCE);

        }

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public override void CreatePeripherals()
        {
            //Configure Calibration Sensor
            CalibrationSensorConfigType calSensorConfig = ConfigurationFileManager.LoadConfigurationFile<CalibrationSensorConfigType>(($"{featuresPath}{HSEFileNames280.CALIBRATION_SENSOR_CONFIG}"));

            Axis calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new DigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            //Configure Build Volume Lights
            BuildVolumeLightsConfigType bvLightsConfig = ConfigurationFileManager.LoadConfigurationFile<BuildVolumeLightsConfigType>(($"{featuresPath}{HSEFileNames280.BUILD_VOLUME_LIGHTS_CONFIG}"));

            Axis buildVolumeLights1Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights1Port);
            BuildVolumeLights[0] = new DigitalOutput(buildVolumeLights1Port, bvLightsConfig.BuildVolumeLights1Output);

            Axis buildVolumeLights2Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights2Port);
            BuildVolumeLights[1] = new DigitalOutput(buildVolumeLights2Port, bvLightsConfig.BuildVolumeLights2Output);

            // Configure Vacuum Bed
            VacuumBedConfigType vacuumConfig = ConfigurationFileManager.LoadConfigurationFile<VacuumBedConfigType>(($"{featuresPath}{HSEFileNames280.VACUUM_BED_CONFIG}"));

            Axis vacuumBedPort = Controller101Axes.First(a => a.PortIdChar == vacuumConfig.VaccumBedPort);
            VacuumBed = new DigitalOutput(vacuumBedPort, vacuumConfig.VaccumBedOutput);

            Axis pressureSensorPort = Controller103Axes.First(a => a.PortIdChar == vacuumConfig.PressureSensorPort);
            PressureAlarm = new DigitalInput(pressureSensorPort, vacuumConfig.PressureSensorInput);
        }

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public override void CreateParameters()
        {
            Directory.CreateDirectory($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFilePaths280.AXES_FOLDER}");
            Directory.CreateDirectory($"{ConfigFilePath}{HSEFilePaths280.FEATURES_FOLDER}");

            CNCParameters = ConfigurationFileManager.LoadConfigurationFile<CNCParametersType>($"{ConfigFilePath}{HSEFileNames280.CNC_PARAMS}");
            AgitoParameters = ConfigurationFileManager.LoadConfigurationFile<AgitoParametersType>(($"{ConfigFilePath}{HSEFilePaths280.AGITO_FOLDER}{HSEFileNames280.AGITO_PARAMS}"));
            UserParameters =  ConfigurationFileManager.LoadConfigurationFile<UserParametersType>(($"{ConfigFilePath}{HSEFileNames280.USER_PARAMS}"));
            CalibrationParameters =  ConfigurationFileManager.LoadConfigurationFile<CalibrationParametersType>(($"{featuresPath}{HSEFileNames280.CALIBRATION_PARAMS}"));
            BedMappingParameters =  ConfigurationFileManager.LoadConfigurationFile<BedMappingParametersType>(($"{ConfigFilePath}{HSEFileNames280.BED_MAPPING_PARAMS}"));
            BedParameters = ConfigurationFileManager.LoadConfigurationFile<BedParametersType>(($"{ConfigFilePath}{HSEFileNames280.BED_PARAMS}"));
            BedMapResults = ConfigurationFileManager.LoadConfigurationFile<BedMapResultsType>(($"{ConfigFilePath}{HSEFileNames280.BED_MAP_RESULTS}"));
            BedLevelPoints = ConfigurationFileManager.LoadConfigurationFile<BedLevelPointsType>(($"{ConfigFilePath}{HSEFileNames280.BED_LEVEL_POINTS}"));
            BeastModeParameters = ConfigurationFileManager.LoadConfigurationFile<BeastModeParametersType>(($"{featuresPath}{HSEFileNames280.BEAST_MODE_PARAMS}"));
            SyncBedParameters = ConfigurationFileManager.LoadConfigurationFile<SyncBedParametersType>(($"{featuresPath}{HSEFileNames280.SYNC_BED_PARAMS}"));
            EventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{ConfigFilePath}{HSEFileNames280.EVENT_PARAMS}"));
        }

        /// <summary>
        /// Create status
        /// </summary>
        public override void CreateStatus()
        {
            base.CreateStatus();

            // Add all product specific Status
            CNCStatus = new AgitoCNCStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCNCStatus).CreateStatusList());

            CreatePeripheralStatus();

            _statusMonitor.UpdateBulkMessage();
            _alarmsMonitor.UpdateBulkMessage();
        }

        /// <summary>
        /// Create gcodes
        /// </summary>
        public override void CreateGcodes()
        {
            // Create base G/M/Tcodes
            base.CreateGcodes();

            // Create insances of machine specific gcode classes
            Gcode12_280 G12 = new Gcode12_280();
            Gcode27_280 G27 = new Gcode27_280();
            // Add machine specific gcodes to dictionary
            Codes.Add("G12", G12);
            Codes.Add("G27", G27);
            // Create instances of machine specific mcode classes  
            Mcode140 M140 = new Mcode140();
            Mcode141 M141 = new Mcode141();
            Mcode142 M142 = new Mcode142();
            Mcode190 M190 = new Mcode190();
            Mcode191 M191 = new Mcode191();
            Mcode192 M192 = new Mcode192();
            Mcode255_280 M255 = new Mcode255_280();
            Mcode420 M420 = new Mcode420();

            // Add machine specific mcodes to dictionary
            Codes.Add("M140", M140);
            Codes.Add("M141", M141);
            Codes.Add("M142", M142);
            Codes.Add("M190", M190);
            Codes.Add("M191", M191);
            Codes.Add("M192", M192);
            Codes.Add("M255", M255);
            Codes.Add("M420", M420);
            
            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            Tcode0_280 T0 = new Tcode0_280();
            Tcode1_280 T1 = new Tcode1_280();
            // Add machine specific mcodes to dictionary
            Codes.Add("T0", T0);
            Codes.Add("T1", T1);

            // ----------- Peripheral Mcode register dictionary -----------// 
            // Create the class structures to store registers
            PeripheralRegister M140Reg = new PeripheralRegister();
            PeripheralRegister M141Reg = new PeripheralRegister();
            PeripheralRegister M142Reg = new PeripheralRegister();
            PeripheralRegister M190Reg = new PeripheralRegister();
            PeripheralRegister M191Reg = new PeripheralRegister();
            PeripheralRegister M192Reg = new PeripheralRegister();
            PeripheralRegister M255Reg = new PeripheralRegister();

            // Store request and set registers. 
            M140Reg.requestReg = M140.RequestReg;
            M140Reg.setPointReg = M140.SetPointReg;
            M141Reg.requestReg = M141.RequestReg;
            M141Reg.setPointReg = M141.SetPointReg;
            M142Reg.requestReg = M142.RequestReg;
            M142Reg.setPointReg = M142.SetPointReg;
            M190Reg.requestReg = M190.RequestReg;
            M190Reg.setPointReg = M190.SetPointReg;
            M191Reg.requestReg = M191.RequestReg;
            M191Reg.setPointReg = M191.SetPointReg;
            M192Reg.requestReg = M192.RequestReg;
            M192Reg.setPointReg = M192.SetPointReg;
            M255Reg.requestReg = M255.RequestReg;
            M255Reg.setPointReg = M255.SetPointReg;

            // Add registers to dictionary
            PeripheralMcodeRegisters.Add(140, M140Reg);
            PeripheralMcodeRegisters.Add(141, M141Reg);
            PeripheralMcodeRegisters.Add(142, M142Reg);
            PeripheralMcodeRegisters.Add(190, M190Reg);
            PeripheralMcodeRegisters.Add(191, M191Reg);
            PeripheralMcodeRegisters.Add(192, M192Reg);
            PeripheralMcodeRegisters.Add(255, M255Reg);
        }
    }
}
