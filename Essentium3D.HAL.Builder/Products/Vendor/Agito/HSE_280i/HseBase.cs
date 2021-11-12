using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using Essentium3D.Agito.Domain.Extensions;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base implementation commont to both single and dual head hse products. i.e. dualHeadHse should also derive from hseBase
    /// </summary>
    public abstract class HseBase : IBuilder, IMachineStatus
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

        protected string axisFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";
        // private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        // private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        // private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        protected string LogDataFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.LOG_DATA_FOLDER}";
        protected string configFilePath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}";
        protected List<AgitoToolhead> _toolHeads = new List<AgitoToolhead>();
        protected Register _enableDynamicJogLimits;
        protected Register _safeToolHeadDistance;
        protected IStatusHandler _statusHandler;

        #endregion Members

        #region Properties

        public IHAL_EventHandler HAL_EventHandler { get; set; }

        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        internal List<Controller> Controllers { get; set; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CNCParametersType CNCParameters { get; set; }

        /// <summary>
        /// AgitoParameters
        /// </summary>
        public AgitoParametersType AgitoParameters { get; internal set; }

        /// <summary>
        /// ProductParameters
        /// </summary>
        public ProductParametersType ProductParameters { get; set; }

        /// <summary>
        /// CalibrationParameters
        /// </summary>
        public CalibrationParametersType CalibrationParameters { get; set; }

        /// <summary>
        /// BedFindParameters
        /// </summary>
        public BedFindParametersType BedFindParameters { get; set; }

        /// <summary>
        /// UserParameters
        /// </summary>
        public UserParametersType UserParameters { get; set; }

        /// <summary>
        /// MachineParameters
        /// </summary>
        public MachineParametersType MachineParameters { get; set; }

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolHeadStatus> ToolHeadStatusList => _statusHandler.ToolHeadStatusList;

        /// <summary>
        /// MiscStatus
        /// </summary>
        public IMiscStatus MiscStatus => _statusHandler.MiscStatus;

        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICNCStatus CNCStatus => _statusHandler.CNCStatus;

        /// <summary>
        /// BedStatus
        /// </summary>
        public IBedStatus BedStatus => _statusHandler.BedStatus;

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis X0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Y0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Z1 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z2 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z3 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected AgitoExtruder E0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoHeater H0 { get; set; }

        /// <summary>
        /// T0 Heater
        /// </summary>
        protected AgitoToolhead T0 { get; set; }

        /// <summary>
        /// Agito Controller #0
        /// </summary>

        internal Controller Controller0 { get; set; }
        /// <summary>
        /// Agito Controller #2
        /// </summary>

        internal Controller Controller2 { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        internal List<Axis> Controller0Axes { get; set; }

        /// <summary>
        /// Controller #2 contains the auxiliary Z axes and the Heater
        /// </summary>
        internal List<Axis> Controller2Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        internal Messenger Messenger0 { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #2
        /// </summary>
        internal Messenger Messenger2 { get; set; }

        /// <summary>
        /// Main Axes
        /// </summary>
        protected List<AgitoMainAxis> MainAxes { get; set; }

        /// <summary>
        /// Heaters
        /// </summary>
        protected List<AgitoHeater> Heaters { get; set; }

        /// <summary>
        /// Extruders
        /// </summary>
        protected List<AgitoExtruder> Extruders { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        /// <summary>
        /// Calibration Sensor
        /// </summary>
        public IDigitalInput CalibrationSensor { get; internal set; }

        /// <summary>
        /// Controls the Build Volume Lights 
        /// </summary>
        public IDigitalOutput BuildVolumeLights1 { get; set; }

        /// <summary>
        /// Controls the Build Volume Lights 
        /// </summary>
        public IDigitalOutput BuildVolumeLights2 { get; set; }

        /// <summary>
        /// Controls the Vacuum Bed Pump 
        /// </summary>
        public IDigitalOutput VacuumBed { get; set; }

        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        public IDigitalInput PressureAlarm { get; internal set; }

        #endregion Properties

        #region Constructor

        public HseBase()
        {

        }

        #endregion Constructor

        #region Events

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

        #endregion Events

        #region Methods

        #region Public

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

            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z1 };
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
            H0.Reg_Kp = new Register(Controller102_Registers.KP_H0);
            H0.Reg_Ki = new Register(Controller102_Registers.KI_H0);
            H0.Reg_Kd = new Register(Controller102_Registers.KD_H0);
            H0.Reg_FFW = new Register(Controller102_Registers.FEED_FORWARD_COMPENSATION_H0);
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
            T0.TriggerDistance = MachineParameters.TriggerDistance_T0;
            T0.Reg_HozzleCTE_Num = new Register(Controller101_Registers.HOZZLE_CTE_NUM_T0);
            T0.Reg_HozzleCTE_Den = new Register(Controller101_Registers.HOZZLE_CTE_DEN_T0);

            _enableDynamicJogLimits = new Register(Controller101_Registers.ENABLE_DYNAMIC_JOG_LIMITS);
            _safeToolHeadDistance = new Register(Controller101_Registers.SAFE_TOOLHEAD_DISTANCE);

        }

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public virtual void CreatePeripherals()
        {
            Axis calSensorAxis = Controller0Axes.First(a => a.PortIdChar == AgitoParameters.CalibrationSensorPort);
            CalibrationSensor = new DigitalInput(calSensorAxis, AgitoParameters.CalibrationSensorInput);

            Axis buildVolumeLights1Port = Controller0Axes.First(a => a.PortIdChar == AgitoParameters.BuildVolumeLights1Port);
            BuildVolumeLights1 = new DigitalOutput(buildVolumeLights1Port, AgitoParameters.BuildVolumeLights1Output);

            Axis buildVolumeLights2Port = Controller0Axes.First(a => a.PortIdChar == AgitoParameters.BuildVolumeLights2Port);
            BuildVolumeLights2 = new DigitalOutput(buildVolumeLights2Port, AgitoParameters.BuildVolumeLights2Output);

            Axis vacuumBedPort = Controller0Axes.First(a => a.PortIdChar == AgitoParameters.VaccumBedPort);
            VacuumBed = new DigitalOutput(vacuumBedPort, AgitoParameters.VaccumBedOutput);

            Axis pressureSensorPort = Controller2Axes.First(a => a.PortIdChar == AgitoParameters.PressureSensorPort);
            PressureAlarm = new DigitalInput(pressureSensorPort, AgitoParameters.PressureSensorInput);
        }

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public virtual void CreateConfigurations()
        {
            CNCParameters = ConfigurationFileManager.LoadConfigurationFile<CNCParametersType>($"{configFilePath}{HSEFileNames.CNC_PARAMS}");
            AgitoParameters = ConfigurationFileManager.LoadConfigurationFile<AgitoParametersType>(($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.AGITO_PARAMS}"));
            ProductParameters = ConfigurationFileManager.LoadConfigurationFile<ProductParametersType>(($"{configFilePath}{HSEFileNames.PRODUCT_PARAMS}"));
            MachineParameters = ConfigurationFileManager.LoadConfigurationFile<MachineParametersType>(($"{configFilePath}{HSEFileNames.MACHINE_PARAMS}"));
            UserParameters = ConfigurationFileManager.LoadConfigurationFile<UserParametersType>(($"{configFilePath}{HSEFileNames.USER_PARAMS}"));
            CalibrationParameters = ConfigurationFileManager.LoadConfigurationFile<CalibrationParametersType>(($"{configFilePath}{HSEFileNames.CALIBRATION_PARAMS}"));
            BedFindParameters = ConfigurationFileManager.LoadConfigurationFile<BedFindParametersType>(($"{configFilePath}{HSEFileNames.BEDFIND_PARAMS}"));
        }

        /// <summary>
        /// Create status
        /// </summary>
        public virtual void CreateStatus()
        {
            _statusHandler = new StatusMonitor(Controllers, _toolHeads, new List<Messenger> { Messenger0, Messenger2 }, SynchronizedAxes, this);

            EventParametersType eventParameters = ConfigurationFileManager.LoadConfigurationFile<EventParametersType>(($"{configFilePath}{HSEFileNames.EVENT_PARAMS}"));

            HAL_EventHandler = new AgitoEventHandler(Controllers, _toolHeads, new List<Messenger> { Messenger0, Messenger2 }, SynchronizedAxes, this, eventParameters);
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #endregion Methods

        #region Nested

        private class StatusMonitor : AgitoMonitor, IStatusHandler
        {
            #region Members

            private readonly List<AgitoToolhead> _toolHeads;
            private readonly List<Controller> _controllers;
            private readonly List<Axis> _syncAxes;
            private readonly IProduct _product;
            private CNC _cnc;

            #endregion Members

            #region Properties

            public List<IToolHeadStatus> ToolHeadStatusList { get; private set; } = new List<IToolHeadStatus>();
            public IMiscStatus MiscStatus { get; private set; }
            public ICNCStatus CNCStatus { get; private set; }
            public IBedStatus BedStatus { get; private set; }

            #endregion Properties

            #region Constructor

            public StatusMonitor(List<Controller> controllers, List<AgitoToolhead> toolheads, List<Messenger> messengers, List<Axis> syncAxes, IProduct product) : base(messengers, product.ProductParameters.StatusRefreshPeriod)
            {
                _toolHeads = toolheads;
                _controllers = controllers;
                _product = product;
                _syncAxes = syncAxes;
                _cnc = controllers[0].CNCA;

                Build();
            }

            #endregion Constructor

            #region Methods

            internal override void CreateAgitoStatusItems()
            {
                foreach (AgitoToolhead toolHead in _toolHeads)
                {
                    AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                    ToolHeadStatusList.Add(toolHeadStatus);
                    base.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
                }

                CNCStatus = new AgitoCNCStatus(_controllers[0]);
                agitoStatusItems.AddRange((CNCStatus as AgitoCNCStatus).CreateStatusList());

                BedStatus = new AgitoBedStatus(_syncAxes);
                agitoStatusItems.AddRange((BedStatus as AgitoBedStatus).CreateStatusList());

                MiscStatus = new AgitoMiscStatus(_messengers, _product);
                agitoStatusItems.AddRange((MiscStatus as AgitoMiscStatus).CreateStatusList());
            }

            #endregion Methods
        }

        #endregion Nested
    }
}
