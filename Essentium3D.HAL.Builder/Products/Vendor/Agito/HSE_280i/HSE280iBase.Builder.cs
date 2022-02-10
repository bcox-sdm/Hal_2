using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Tcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes.Blocking;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase
    {
        private string featuresPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.FEATURES_FOLDER}";
        protected string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";
        protected string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        protected string LogDataFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.LOG_DATA_FOLDER}";
        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_101}");
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            Messenger103 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_103}");
            Messenger103.MessageErrorEvent += Messenger103_MessageErrorEvent;

            _messengers = new List<Messenger> { Messenger101, Messenger103 };
        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public override void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.X0}", Messenger101); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Y0}", Messenger101); //Y xml configuration file
            Z0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z1}", Messenger101); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames.E0}", Messenger101); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z2}", Messenger103); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z3}", Messenger103); //Z3 xml configuration file

            // Messenger101 is the CNC messenger
            // Messenger103 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames.H0}", Messenger103, Messenger101); //H xml configuration file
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
            Controller101 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controller103 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_103}", Controller103Axes, Messenger103);
            Controllers = new List<Controller> { Controller101, Controller103 };
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(Controller101_Registers.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Controller101_Registers.EXTRUDER_KVALUE_E0);
            E0.CncMotionMode = new Register(Controller101_Registers.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Controller101_Registers.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Controller101_Registers.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Controller101_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(Controller101_Registers.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();

            H0.Reg_AboveTemperature = new Register(Controller101_Registers.ABOVE_TEMPERATURE_H0);
            H0.Reg_MaxLimit = new Register(Controller101_Registers.TEMPERATURE_MAX_LIMIT_H0);
            H0.Reg_MinLimit = new Register(Controller101_Registers.TEMPERATURE_MIN_LIMIT_H0);
            H0.Reg_Temperature = new Register(Controller101_Registers.TEMPERATURE_H0);
            H0.Reg_TemperatureReference = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H0);
            H0.Reg_Kp = new Register(Controller103_Registers.KP_H0);
            H0.Reg_Ki = new Register(Controller103_Registers.KI_H0);
            H0.Reg_Kd = new Register(Controller103_Registers.KD_H0);
            H0.Reg_FFW = new Register(Controller103_Registers.FEED_FORWARD_COMPENSATION_H0);
            H0.Reg_TemperatureSetFlag = new Register(Controller101_Registers.TEMPERATURE_SET_FLAG_H0);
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
            T0 = ToolheadFactory.Instance.Create(new List<Axis> { X0, Y0, Z0 }, E0, H0, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_0}");
            _toolHeads.Add(T0);
            T0._partFan = new SlowPWM(Messenger101,
                                new Register(Controller101_Registers.PART_FAN_T0_ENABLE),
                                new Register(Controller101_Registers.PART_FAN_T0_DUTY));
            T0.Reg_StartTouchRoutine = new Register(Controller101_Registers.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(Controller101_Registers.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(Controller101_Registers.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(Controller101_Registers.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Controller101_Registers.HOZZLE_CTE_DEN_T0);

            _enableDynamicJogLimits = new Register(Controller101_Registers.ENABLE_DYNAMIC_JOG_LIMITS);
            _safeToolHeadDistance = new Register(Controller101_Registers.SAFE_TOOLHEAD_DISTANCE);

        }

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public override void CreatePeripherals()
        {
            //Configure Calibration Sensor
            CalibrationSensorConfigType calSensorConfig = ConfigurationFileManager.LoadConfigurationFile<CalibrationSensorConfigType>(($"{featuresPath}{HSEFileNames.CALIBRATION_SENSOR_CONFIG}"));

            Axis calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new DigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            //Configure Build Volume Lights
            BuildVolumeLightsConfigType bvLightsConfig = ConfigurationFileManager.LoadConfigurationFile<BuildVolumeLightsConfigType>(($"{featuresPath}{HSEFileNames.BUILD_VOLUME_LIGHTS_CONFIG}"));

            Axis buildVolumeLights1Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights1Port);
            BuildVolumeLights[0] = new DigitalOutput(buildVolumeLights1Port, bvLightsConfig.BuildVolumeLights1Output);

            Axis buildVolumeLights2Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights2Port);
            BuildVolumeLights[1] = new DigitalOutput(buildVolumeLights2Port, bvLightsConfig.BuildVolumeLights2Output);

            // Configure Vacuum Bed
            VacuumBedConfigType vacuumConfig = ConfigurationFileManager.LoadConfigurationFile<VacuumBedConfigType>(($"{featuresPath}{HSEFileNames.VACUUM_BED_CONFIG}"));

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
            Directory.CreateDirectory($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}");
            Directory.CreateDirectory($"{configFilePath}{HSEFilePaths.FEATURES_FOLDER}");

            CNCParameters = ConfigurationFileManager.LoadConfigurationFile<CNCParametersType>($"{configFilePath}{HSEFileNames.CNC_PARAMS}");
            AgitoParameters = ConfigurationFileManager.LoadConfigurationFile<AgitoParametersType>(($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.AGITO_PARAMS}"));
            UserParameters =  ConfigurationFileManager.LoadConfigurationFile<UserParametersType>(($"{configFilePath}{HSEFileNames.USER_PARAMS}"));
            CalibrationParameters =  ConfigurationFileManager.LoadConfigurationFile<CalibrationParametersType>(($"{featuresPath}{HSEFileNames.CALIBRATION_PARAMS}"));
            BedMappingParameters =  ConfigurationFileManager.LoadConfigurationFile<BedMappingParametersType>(($"{configFilePath}{HSEFileNames.BED_MAPPING_PARAMS}"));
            BedParameters = ConfigurationFileManager.LoadConfigurationFile<BedParametersType>(($"{configFilePath}{HSEFileNames.BED_PARAMS}"));
            BedMapResults = ConfigurationFileManager.LoadConfigurationFile<BedMapResultsType>(($"{configFilePath}{HSEFileNames.BED_MAP_RESULTS}"));
            BedLevelPoints = ConfigurationFileManager.LoadConfigurationFile<BedLevelPointsType>(($"{configFilePath}{HSEFileNames.BED_LEVEL_POINTS}"));
            BeastModeParameters = ConfigurationFileManager.LoadConfigurationFile<BeastModeParametersType>(($"{featuresPath}{HSEFileNames.BEAST_MODE_PARAMS}"));
            SyncBedParameters = ConfigurationFileManager.LoadConfigurationFile<SyncBedParametersType>(($"{featuresPath}{HSEFileNames.SYNC_BED_PARAMS}"));
            EventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{configFilePath}{HSEFileNames.EVENT_PARAMS}"));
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
            Gcode12 G12 = new Gcode12();
            Gcode27 G27 = new Gcode27();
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
            Mcode255 M255 = new Mcode255();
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
            Tcode0 T0 = new Tcode0();
            Tcode1 T1 = new Tcode1();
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
