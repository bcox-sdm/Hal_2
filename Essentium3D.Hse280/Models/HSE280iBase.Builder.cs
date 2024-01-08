using CommonNet6;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Monitors;
using Essentium3D.Hse280.Settings;

using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase
    {
        protected string axisFilePath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePaths.AGITO_FOLDER}{FilePaths.AXES_FOLDER}";
        private string featuresPath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePaths.FEATURES_FOLDER}";
        protected string DryerFanSettingsPath = $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        public override string ConfigFilePath => $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        protected string LogDataFilePath = $"{FilePaths.ESSENTIUM_FOLDER}{FilePaths.LOG_DATA_FOLDER}";

        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public override void CreateCommunicationPorts()
        {
            Messenger101 = MessagingFactory.Instance.Create($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.MESSENGER_101}");
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            Messenger103 = MessagingFactory.Instance.Create($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.MESSENGER_103}");
            Messenger103.MessageErrorEvent += Messenger103_MessageErrorEvent;

            _messengers = new List<Messenger> { Messenger101, Messenger103 };
        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public override void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{FileNames.X0}", Messenger101); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{FileNames.Y0}", Messenger101); //Y xml configuration file
            Z0 = MainAxisFactory.Instance.Create($"{axisFilePath}{FileNames.Z1}", Messenger101); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{FileNames.E0}", Messenger101); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{axisFilePath}{FileNames.Z2}", Messenger103); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{axisFilePath}{FileNames.Z3}", Messenger103); //Z3 xml configuration file

            // Messenger101 is the CNC messenger
            // Messenger103 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{FileNames.H0}", Messenger103, Messenger101); //H xml configuration file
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
            Controller101 = ControllerFactory.Instance.Create($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controller103 = ControllerFactory.Instance.Create($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.CONTROLLER_103}", Controller103Axes, Messenger103);
            Controllers = new List<Controller> { Controller101, Controller103 };
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public override void CreateCncAxes()
        {
            E0.CncTarget = new Register(registers.Controller101.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(registers.Controller101.EXTRUDER_KVALUE_E0);
            E0.CncMotionMode = new Register(registers.Controller101.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(registers.Controller101.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(registers.Controller101.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(registers.Controller101.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.JamDetectionCounter = new Register(registers.Controller101.JAM_DETECTION_COUNTER_E0);
            E0.SetRegisters();

            H0.Reg_AboveTemperature = new Register(registers.Controller101.ABOVE_TEMPERATURE_H0);
            H0.Reg_MaxLimit = new Register(registers.Controller101.TEMPERATURE_MAX_LIMIT_H0);
            H0.Reg_MinLimit = new Register(registers.Controller101.TEMPERATURE_MIN_LIMIT_H0);
            H0.Reg_Temperature = new Register(registers.Controller101.TEMPERATURE_H0);
            H0.Reg_TemperatureReference = new Register(registers.Controller101.TEMPERATURE_REFERENCE_H0);
            H0.Reg_Kp = new Register(registers.Controller103.KP_H0);
            H0.Reg_Ki = new Register(registers.Controller103.KI_H0);
            H0.Reg_Kd = new Register(registers.Controller103.KD_H0);
            H0.Reg_FFW = new Register(registers.Controller103.FEED_FORWARD_COMPENSATION_H0);
            H0.Reg_TemperatureSetFlag = new Register(registers.Controller101.TEMPERATURE_SET_FLAG_H0);
            H0.SetRegisters();

            //Initialize CNC Axes
            Controller101.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };
            Controller101.CNCB.InvolvedAxes = new List<Axis> { X0, Y0, Z0 };

            //Configure ConversionUtilities
            ConversionUtilities.ConfigurePathUnitsConversion(X0.InitialConfiguration.UserUnitsDenominator / X0.InitialConfiguration.UserUnitsNumerator);
            ConversionUtilities.ConfigurePathUnitsConversion(Z0.InitialConfiguration.UserUnitsDenominator / Z0.InitialConfiguration.UserUnitsNumerator);

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public override void CreateToolHead()
        {
            var settings = ToolheadT0Settings.Load($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.TOOLHEAD_0}");
            
            T0 = new AgitoHse280Toolhead(new List<Axis> { X0, Y0, Z0 }, E0, H0, settings)
            {
                PartFan = new AgitoSlowPwm(Messenger101, new Register(registers.Controller101.PART_FAN_T1_ENABLE), new Register(registers.Controller101.PART_FAN_T1_DUTY)),
            };
            T0.Reg_StartTouchRoutine = new Register(registers.Controller101.START_TOUCH_ROUTINE_T0);
            T0.Reg_TouchDone = new Register(registers.Controller101.TOUCH_DONE_T0);
            T0.Reg_TouchSample = new Register(registers.Controller101.SAMPLE_T0);
            T0.Reg_HozzleCTE_Num = new Register(registers.Controller101.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(registers.Controller101.HOZZLE_CTE_DEN_T0);

            _enableDynamicJogLimits = new Register(registers.Controller101.ENABLE_DYNAMIC_JOG_LIMITS);
            _safeToolHeadDistance = new Register(registers.Controller101.SAFE_TOOLHEAD_DISTANCE);
            _toolHeads.Add(T0);
        }

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public override void CreatePeripherals()
        {
            //Configure Calibration Sensor
            var calSensorConfig = CalibrationSensorSettings.Load(($"{featuresPath}{FileNames.CALIBRATION_SENSOR_CONFIG}"));

            Axis calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new AgitoDigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            //Configure Build Volume Lights
            var bvLightsConfig = BuildVolumeLightSettings.Load(($"{featuresPath}{FileNames.BUILD_VOLUME_LIGHTS_CONFIG}"));

            Axis buildVolumeLights1Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights1Port);
            BuildVolumeLights[0] = new AgitoDigitalOutput(buildVolumeLights1Port, bvLightsConfig.BuildVolumeLights1Output);

            Axis buildVolumeLights2Port = Controller101Axes.First(a => a.PortIdChar == bvLightsConfig.BuildVolumeLights2Port);
            BuildVolumeLights[1] = new AgitoDigitalOutput(buildVolumeLights2Port, bvLightsConfig.BuildVolumeLights2Output);

            // Configure Vacuum Bed
            var vacuumConfig = VacuumBedSettings.Load(($"{featuresPath}{FileNames.VACUUM_BED_CONFIG}"));

            Axis vacuumBedPort = Controller101Axes.First(a => a.PortIdChar == vacuumConfig.VaccumBedPort);
            VacuumBed = new AgitoDigitalOutput(vacuumBedPort, vacuumConfig.VaccumBedOutput);

            Axis pressureSensorPort = Controller103Axes.First(a => a.PortIdChar == vacuumConfig.PressureSensorPort);
            PressureAlarm = new AgitoDigitalInput(pressureSensorPort, vacuumConfig.PressureSensorInput);
        }

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public override void CreateParameters()
        {
            AgitoSettings = AgitoSettings.Load(($"{ConfigFilePath}{FilePaths.AGITO_FOLDER}{FileNames.AGITO_PARAMS}"));
            BedMapResults = BedMapResultSettings.Load(($"{ConfigFilePath}{FileNames.BED_MAP_RESULTS}"));
            BedLevelPoints = BedLevelPointSettings.Load(($"{ConfigFilePath}{FileNames.BED_LEVEL_POINTS}"));
            BedMapSettings = Settings.BedMapSettings.Load(($"{ConfigFilePath}{FileNames.BED_MAPPING_PARAMS}"));
            EventSettings = Settings.EventSettings.Load(($"{ConfigFilePath}{FileNames.EVENT_PARAMS}"));
            UserSettings = Settings.UserSettings.Load(($"{ConfigFilePath}{FileNames.USER_PARAMS}"));
            BedSettings = Settings.BedSettings.Load(($"{ConfigFilePath}{FileNames.BED_PARAMS}"));
            CncSettings = Settings.CncSettings.Load($"{ConfigFilePath}{FileNames.CNC_PARAMS}");
            CalibrationParameters = CalibrationSettings.Load(($"{featuresPath}{FileNames.CALIBRATION_PARAMS}"));
            BeastModeSettings = BeastModeSettings.Load(($"{featuresPath}{FileNames.BEAST_MODE_PARAMS}"));
            SyncBedParameters = SyncBedSettings.Load(($"{featuresPath}{FileNames.SYNC_BED_PARAMS}"));
        }

        /// <summary>
        /// Create status
        /// </summary>
        public override void CreateStatus()
        {
            base.CreateStatus();

            // Instiate
            ToolHeadStatusList = new List<IToolStatus>();

            foreach (var toolHead in _toolHeads)
            {
                var toolHeadStatus = new AgitoToolheadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            foreach (var toolHead in _toolHeads)
            {
                //TODO: Change to dynamic assignment of Z bed or add property to AgitoToolHead
                var toolHeadAlarms = new AgitoToolheadAlarms(toolHead, toolHead.ID == 0);

                ToolHeadAlarmsList.Add(toolHeadAlarms);

                _alarmsMonitor.agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());
            }

            // Add all product specific Status
            CNCStatus = new AgitoCncStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCncStatus).CreateStatusList());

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
            GCode1 G1 = new GCode1();
            GCode12 G12 = new GCode12();
            GCode27 G27 = new GCode27();
            // Add machine specific gcodes to dictionary
            Codes.Add("G1", G1);
            Codes.Add("G12", G12);
            Codes.Add("G27", G27);

            // Create instances of machine specific mcode classes  
            Mcode107 M107 = new Mcode107(_toolHeads);
            Mcode142 M142 = new Mcode142();
            Mcode192 M192 = new Mcode192();
            MCode255 M255 = new MCode255();
            // Add machine specific mcodes to dictionary
            Codes.Add("M107", M107);
            Codes.Add("M142", M142);
            Codes.Add("M192", M192);
            Codes.Add("M255", M255);

            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            TCode0 T0 = new TCode0();
            TCode1 T1 = new TCode1();
            // Add machine specific mcodes to dictionary
            Codes.Add("T0", T0);
            Codes.Add("T1", T1);

            // ----------- Peripheral Mcode register dictionary -----------// 
            PeripheralMCode.Add(107, M107);
            PeripheralMCode.Add(142, M142);
            PeripheralMCode.Add(192, M192);
            PeripheralMCode.Add(255, M255);

            #region DEPRICATED Delete this
            // Create the class structures to store registers
            PeripheralRegister M140Reg = new PeripheralRegister();
            PeripheralRegister M141Reg = new PeripheralRegister();
            PeripheralRegister M142Reg = new PeripheralRegister();
            PeripheralRegister M190Reg = new PeripheralRegister();
            PeripheralRegister M191Reg = new PeripheralRegister();
            PeripheralRegister M192Reg = new PeripheralRegister();
            PeripheralRegister M255Reg = new PeripheralRegister();

            // Store request and set registers. 
            //M140Reg.requestReg = M140.RequestReg;
            //M140Reg.setPointReg = M140.SetpointReg;
            //M141Reg.requestReg = M141.RequestReg;
            //M141Reg.setPointReg = M141.SetpointReg;
            //M142Reg.requestReg = M142.RequestReg;
            //M142Reg.setPointReg = M142.SetpointReg;
            //M190Reg.requestReg = M190.RequestReg;
            //M190Reg.setPointReg = M190.SetpointReg;
            //M191Reg.requestReg = M191.RequestReg;
            //M191Reg.setPointReg = M191.SetpointReg;
            //M192Reg.requestReg = M192.RequestReg;
            //M192Reg.setPointReg = M192.SetpointReg;
            //M255Reg.requestReg = M255.RequestReg;
            //M255Reg.setPointReg = M255.SetpointReg;

            // Add registers to dictionary
            PeripheralMcodeRegisters.Add(140, M140Reg);
            PeripheralMcodeRegisters.Add(141, M141Reg);
            PeripheralMcodeRegisters.Add(142, M142Reg);
            PeripheralMcodeRegisters.Add(190, M190Reg);
            PeripheralMcodeRegisters.Add(191, M191Reg);
            PeripheralMcodeRegisters.Add(192, M192Reg);
            PeripheralMcodeRegisters.Add(255, M255Reg);
            #endregion
        }
    }
}
