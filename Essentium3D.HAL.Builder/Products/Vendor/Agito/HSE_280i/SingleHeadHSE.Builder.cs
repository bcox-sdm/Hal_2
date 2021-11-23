using System.Collections.Generic;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;
using System.Linq;
using Newtonsoft.Json;
using System.IO;
using System;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE : IBuilder
    {
        #region Config Files Namespaces
        private string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        private string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";
        private string featuresPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.FEATURES_FOLDER}";
        private string LogDataFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.LOG_DATA_FOLDER}";
        //private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        //private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        //private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        #endregion

        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            CreateConfigurations();
            CreateCommunicationPorts();
            CreateAxes();
            CreateAxesList();
            CreateControllers();
            CreateCncAxes();
            CreatePeripherals();
            CreateToolHead();
            CreateStatus();
        }


        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public virtual void CreateCommunicationPorts()
        {

            Messenger0 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_101}");
            Messenger2 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_103}");

            Messenger0.MessageErrorEvent += Messenger0_MessageErrorEvent;
            Messenger2.MessageErrorEvent += Messenger2_MessageErrorEvent;

            //Messenger0.MessageErrorEvent += _OnAgitoError;
            //Messenger2.MessageErrorEvent += _OnAgitoError;

        }

        public static void Messenger0_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_101: {error}");
            Logger.WriteLine("-----------------------------");

        }

        public static void Messenger2_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_103: {error}");
            Logger.WriteLine("-----------------------------");

        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public virtual void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.X0}", Messenger0); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Y0}", Messenger0); //Y xml configuration file
            Z1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z1}", Messenger0); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames.E0}", Messenger0); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z2}", Messenger2); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z3}", Messenger2); //Z3 xml configuration file

            // Messenger0 is the CNC messenger
            // Messenger2 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames.H0}", Messenger2, Messenger0); //H xml configuration file
        }

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public virtual void CreateAxesList()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller2Axes = new List<Axis> { Z2, Z3, H0 };

            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z1};
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<AgitoHeater> { H0 };
            Extruders = new List<AgitoExtruder> { E0 };
        }

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public virtual void CreateControllers()
        {
            Controller0 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_101}", Controller0Axes, Messenger0);
            Controller2 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_103}", Controller2Axes, Messenger2);
            Controllers = new List<Controller> { Controller0, Controller2 };
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public virtual void CreateCncAxes()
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
            Controller0.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };
            Controller0.CNCB.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public virtual void CreateToolHead()
        {
            T0 = ToolheadFactory.Instance.Create(new List<AgitoMainAxis> { X0, Y0, Z1 }, E0, H0, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_0}");
            _toolHeads.Add(T0);
            T0._partFan = new SlowPWM(Messenger0,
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

        public virtual void CreatePeripherals()
        {
            //Configure Calibration Sensor
            CalibrationSensorConfig calSensorConfig = ConfigurationFileManager.LoadConfigurationFile<CalibrationSensorConfig>(($"{featuresPath}{HSEFileNames.CALIBRATION_SENSOR_CONFIG}"));

            Axis calSensorAxis = Controller0Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new DigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            //Configure Build Volume Lights
            BuildVolumeLightsConfig bvLightsConfig = ConfigurationFileManager.LoadConfigurationFile<BuildVolumeLightsConfig>(($"{featuresPath}{HSEFileNames.BUILD_VOLUME_LIGHTS_CONFIG}"));

            Axis buildVolumeLights1Port = Controller0Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights1Port);
            BuildVolumeLights1 = new DigitalOutput(buildVolumeLights1Port, bvLightsConfig.BuildVolumeLights1Output);

            Axis buildVolumeLights2Port = Controller0Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights2Port);
            BuildVolumeLights2 = new DigitalOutput(buildVolumeLights2Port, bvLightsConfig.BuildVolumeLights2Output);

            // Configure Vacuum Bed
            VacuumBedConfig vacuumConfig = ConfigurationFileManager.LoadConfigurationFile<VacuumBedConfig>(($"{featuresPath}{HSEFileNames.VACUUM_BED_CONFIG}"));

            Axis vacuumBedPort = Controller0Axes.First(a => a.PortIdChar == vacuumConfig.VaccumBedPort);
            VacuumBed = new DigitalOutput(vacuumBedPort, vacuumConfig.VaccumBedOutput);

            Axis pressureSensorPort = Controller2Axes.First(a => a.PortIdChar == vacuumConfig.PressureSensorPort);
            PressureAlarm = new DigitalInput(pressureSensorPort, vacuumConfig.PressureSensorInput);
        }

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public virtual void CreateConfigurations()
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

        }


        public virtual void CreateStatus()
        {
            StatusParametersType statusParameters = ConfigurationFileManager.LoadConfigurationFile<StatusParametersType>(($"{configFilePath}{HSEFileNames.STATUS_PARAMS}"));


            // Status Handler
            StatusHandler = new AgitoStatusHandler(Controllers, _toolHeads, new List<Messenger> { Messenger0, Messenger2}, SynchronizedAxes, this, statusParameters);
            // Event Handler
            EventParametersType eventParameters =  ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{configFilePath}{HSEFileNames.EVENT_PARAMS}"));
            HAL_EventHandler = new AgitoEventHandler(Controllers, _toolHeads, new List<Messenger> { Messenger0, Messenger2 }, SynchronizedAxes, this, eventParameters, BeastModeParameters);
        }
    }
}
