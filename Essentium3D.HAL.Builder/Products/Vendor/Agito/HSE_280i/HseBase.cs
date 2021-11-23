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
using System.IO;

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
        internal StatusMonitor _statusMonitor { get; set; }

        #endregion Members

        #region Properties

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
        /// UserParameters
        /// </summary>
        public UserParametersType UserParameters { get; set; }

        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public BedParametersType BedParameters { get; set; }


        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolHeadStatus> ToolHeadStatusList { get; private set; } = new List<IToolHeadStatus>();



        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICNCStatus CNCStatus { get; private set; }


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

        internal Controller Controller101 { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        internal List<Axis> Controller101Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        internal Messenger Messenger101 { get; set; }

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



        #endregion Properties

        #region Constructor

        public HseBase()
        {

        }

        #endregion Constructor

        #region Events

        public static void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_101: {error}");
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
            Messenger101 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_101}");
            Messenger101.MessageErrorEvent += Messenger101_MessageErrorEvent;

            //Messenger0.MessageErrorEvent += _OnAgitoError;
            //Messenger2.MessageErrorEvent += _OnAgitoError;

        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public virtual void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.X0}", Messenger101); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Y0}", Messenger101); //Y xml configuration file
            Z1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z1}", Messenger101); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames.E0}", Messenger101); //E xml configuration file

            // Messenger0 is the CNC messenger
            // Messenger2 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames.H0}", Messenger101, Messenger101); //H xml configuration file
        }

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public virtual void CreateAxesList()
        {
            Controller101Axes = new List<Axis> { X0, Y0, Z1, E0 };

            MainAxes = new List<AgitoMainAxis> { X0, Y0, Z1 };

            Heaters = new List<AgitoHeater> { H0 };
            Extruders = new List<AgitoExtruder> { E0 };
        }

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public virtual void CreateControllers()
        {
            Controller101 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_101}", Controller101Axes, Messenger101);
            Controllers = new List<Controller> { Controller101 };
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
            Controller101.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };
            Controller101.CNCB.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public virtual void CreateToolHead()
        {
            T0 = ToolheadFactory.Instance.Create(new List<AgitoMainAxis> { X0, Y0, Z1 }, E0, H0, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_0}");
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
        public virtual void CreatePeripherals()
        {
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
            //BedMappingParameters =  ConfigurationFileManager.LoadConfigurationFile<BedMappingParametersType>(($"{configFilePath}{HSEFileNames.BED_MAPPING_PARAMS}"));
            BedParameters = ConfigurationFileManager.LoadConfigurationFile<BedParametersType>(($"{configFilePath}{HSEFileNames.BED_PARAMS}"));

        }

        /// <summary>
        /// Create status
        /// </summary>
        public virtual void CreateStatus()
        {
            StatusParametersType statusParameters = ConfigurationFileManager.LoadConfigurationFile<StatusParametersType>(($"{configFilePath}{HSEFileNames.STATUS_PARAMS}"));

            _statusMonitor = new StatusMonitor(new List<Messenger> { Messenger101 }, statusParameters.StatusRefreshPeriod);
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                _statusMonitor.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            CNCStatus = new AgitoCNCStatus(Controller101);
            _statusMonitor.agitoStatusItems.AddRange((CNCStatus as AgitoCNCStatus).CreateStatusList());

            //SyncBedStatus = new AgitoBedStatus(_syncAxes);
            //agitoStatusItems.AddRange((SyncBedStatus as AgitoBedStatus).CreateStatusList());

            //MiscStatus = new AgitoMiscStatus(_messengers, _product);
            //agitoStatusItems.AddRange((MiscStatus as AgitoMiscStatus).CreateStatusList());
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #endregion Methods

        #region Nested

        //TODO: Eliminate StatusMonitor and convert AgitoMonitor to concrete class
        internal class StatusMonitor : AgitoMonitor
        {
            #region Members

            #endregion Members

            #region Properties

            #endregion Properties

            #region Constructor

            public StatusMonitor(List<Messenger> messengers, int statusRefreshPeriod) : base(messengers, statusRefreshPeriod)
            {
                Build();
            }

            #endregion Constructor

            #region Methods

            //TODO: Replace for Dependancy injection to eliminate StatusMonitorclass and convert AgitoMonitor to concrete class instead of abstract
            internal override void CreateAgitoStatusItems()
            {
                
            }

            #endregion Methods
        }

        #endregion Nested
    }
}
