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
using System.Threading;
using Newtonsoft.Json;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Blocking.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Blocking.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Gcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Tcodes;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base implementation commont to both single and dual head hse products. i.e. dualHeadHse should also derive from hseBase
    /// </summary>
    public abstract class HseBase : IBuilder, IProductBase, IMachineStatus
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
        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected AgitoToolhead _currentToolhead => _toolHeads[ActiveToolHeadId];
        internal StatusMonitor _statusMonitor { get;  set; }

        public Dictionary<int, ICode> mCodes = new Dictionary<int, ICode>();
        public Dictionary<int, ICode> gCodes = new Dictionary<int, ICode>();
        public Dictionary<int, ICode> tCodes = new Dictionary<int, ICode>();
        #endregion Members

        #region Properties
        public List<IToolHeadHSE> ToolHeads => _toolHeads.ToList<IToolHeadHSE>();
        public IToolHeadHSE CurrentToolHead => _currentToolhead;
        public  abstract IHAL_EventHandler HAL_EventHandler { get; internal set; }

        public double Feedrate => GetFeedRate();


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
        public List<IToolHeadStatus> ToolHeadStatusList { get; protected set; } = new List<IToolHeadStatus>();



        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICNCStatus CNCStatus { get; protected set; }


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

        public double XYDistance { get => UserParameters.XYDistance; set => UserParameters.XYDistance = value; }

        public double ZDistance { get => UserParameters.ZDistance; set => UserParameters.ZDistance = value; }

        public double EDistance { get => UserParameters.EDistance; set => UserParameters.EDistance = value; }

        public double XYSpeed { get => UserParameters.XYSpeed; set => UserParameters.XYSpeed = value; }

        public double ZSpeed { get => UserParameters.ZSpeed; set => UserParameters.ZSpeed = value; }

        public double ESpeed { get => UserParameters.ESpeed; set => UserParameters.ESpeed = value; }

        public int ActiveToolHeadId { get; set; }

        public bool IsAborted { get; protected set; }

        public bool IsChecking { get; protected set; }
        public bool IsMoving
        {
            get
            {
                var flag = false;
                _toolHeads.ForEach(t => flag |= t.IsInMotion);
                return flag;
            }
        }

        public bool IsConnected
        {
            get
            {
                bool connected = true;
                Controllers.ForEach(c => connected &= c.IsConnected);
                return connected;
            }
        }

        public bool IsPrinting => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;

        public bool IsCNCPaused => Controller101.CNCA.IsPaused;

        public virtual bool IsHoming
        {
            get
            {
                bool isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);
                return isHoming;
            }
        }

        public virtual bool IsHomeSuccessful
        {
            get
            {
                bool isHomeSuccessful = true;
                _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);
                return isHomeSuccessful;
            }
        }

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
        public abstract void CreateCommunicationPorts();

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public abstract void CreateAxes();

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public abstract void CreateAxesList();

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public abstract void CreateControllers();

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public abstract void CreateCncAxes();

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public abstract void CreateToolHead();

        /// <summary>
        /// Create peripherals.
        /// </summary>
        public abstract void CreatePeripherals();

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public abstract void CreateConfigurations();

        /// <summary>
        /// Create status
        /// </summary>
        public abstract void CreateStatus();


        public abstract void SetHomePositions();
        public abstract void PrepareMachine();
        public abstract void Recover();
        public abstract dynamic GetStatus();

        public void ResetLatchedErrors()
        {
            IsAborted = false;
            HAL_EventHandler.ClearLatchedErrors();
        }

        private double GetFeedRate()
        {
            if (IsPrinting)
            {
                return Controller101.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller101.CNCA.DPosRef);
            }

            return _currentToolhead.Speed;
        }

        public virtual void AbortAll()
        {
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
        }

        public void StopAll()
        {
            MainAxes.ForEach(a => a.Stop());
            Extruders.ForEach(e => e.Stop());
        }
        public virtual bool HomeAll()
        {
            Z1.Home();

            Thread.Sleep(BedParameters.HomeWait);

            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (axis == Z1)
                {
                    continue;
                }
                axis.Home();
            }

            int i = 0;
            while (ToolHeads.Any(t => t.IsInMotion))
            {
                i = (i + 1) % 20;
                if (i == 0)
                {
                    Logger.WriteLine("Waiting for axes to stop");
                }
            }


            // This sets the max limit to the home position + offset, no matter the max limit was before. 
            // - Protects against not being able to complete a home sequence if someone messed up the z max limit value. 
            BedParameters.MaxLimit = Math.Round(BedParameters.HomePosition + BedParameters.MaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.
                                                                                                             // serialize JSON directly to a file
            string bedParamsPath = $"{configFilePath}{HSEFileNames.BED_PARAMS}";
            File.WriteAllText(bedParamsPath, JsonConvert.SerializeObject(BedParameters, Formatting.Indented));

            SetDefaultLimits();

            // If home is successful and we get to the end of the routine, return true.
            return IsHomeSuccessful;
        }


        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        void SetDefaultLimits()
        {
            //Set Limits,
            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.Disable();
                th._y.Disable();
                th._x.SetPositionLimits(th.X.MinPositionLimit, th.X.MaxPositionLimit);
                th._y.SetPositionLimits(th.Y.MinPositionLimit, th.Y.MaxPositionLimit);
                th._x.Enable();
                th._y.Enable();
            }

            SetZLimits(false);

        }


        /// <summary>
        /// Set z limits to hozzle with max offset if in print, this way both heads print.
        /// Set z limits to hozzle with min offset otherwise, this way you can not jog into either hozzle.
        /// </summary>
        /// <param name="inPrint"></param>
        public virtual void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset;
            zLimitOffset = _toolHeads[0].Offsets[2];

            Z1.Disable();
            Z1.SetPositionLimits(BedParameters.MinLimit + zLimitOffset, BedParameters.MaxLimit);
            Z1.Enable();
        }

        public virtual void EnableAll()
        {
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
            Heaters.ForEach(h => h.Enable());
        }


        public void MoveToPoint(double x, double y, double z, bool safeZFirst = false)
        {
            _currentToolhead.Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & _currentToolhead.Z.IsInMotion)
            {
                Thread.Sleep(50);
                if (IsAborted)
                {
                    return;
                }
            }
            if (IsAborted)
            {
                return;
            }
            _currentToolhead.X.MoveAbsolute(x, XYSpeed);
            _currentToolhead.Y.MoveAbsolute(y, XYSpeed);
        }

        public void GroupMoveRelative(MoveRelativeCommand distances)
        {
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? this.ZSpeed : distances.ZSpeed);
        }

        public virtual void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
        }

        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controllers.Any(c => c.AxesError);

        /// <summary>
        /// Connect to control system
        /// </summary>
        public virtual void Connect()
        {
            bool successful = true;
            foreach (Controller controller in Controllers)
            {
                successful = controller.Connect();
                if (!successful)
                {
                    (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.COMMUNICATION,
                        $"Controller {controller.Messenger.IpAddress}",
                        "Not possible to Connect, Check connection and configuration"));
                }
            }
            if (successful)
            {
                if (HAL_EventHandler.Configuration.EnableVersionCheck)
                {
                    Logger.WriteLine("\n***** Checking Versions ****");
                    HAL_EventHandler.ValidateVersions();
                }
            }
            else
            {
                Disconnect();
            }
        }


        /// <summary>
        /// Disconnect control system
        /// </summary>
        public void Disconnect()
        {
            _statusMonitor.Stop();
            HAL_EventHandler.Stop();
            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.Disconnect();
            }
        }


        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public void CheckSystem()
        {
            IsChecking = true;
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.IsCommutated)
                {
                    axis.StartCommutation();
                    Thread.Sleep(1000);
                }
                if (!axis.IsCommutated)
                    (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", "Missing Commutation"));
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                    (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", $"{AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt)}"));
            }
            IsChecking = false;
        }

        /// <summary>
        /// Reset all axes
        /// </summary>
        public virtual void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = ToolHeadStatusList.Select(th => th.HEnable.Value == ON_OFF.ON).ToList();
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                agitoHeater.Reset();
                if (!b)
                {
                    agitoHeater.Disable();
                }
            }
        }
        #endregion Public

        #region Protected
        void CreateBaseGcodes()
        {
            // ------- Create Gcodes --------------//
            // Create insances of base gcode classes
            Gcode1 G1 = new Gcode1();
            Gcode4 G4 = new Gcode4();
            Gcode28 G28 = new Gcode28();
            Gcode92 G92 = new Gcode92();
            // Add base gcodes to dictionary
            gCodes.Add(1, G1);
            gCodes.Add(4, G4);
            gCodes.Add(28, G28);
            gCodes.Add(92, G92);
            // Create insances of machine specific gcode classes
            Gcode12 G12 = new Gcode12();
            Gcode27 G27 = new Gcode27();
            // Add machine specific gcodes to dictionary
            gCodes.Add(12, G12);
            gCodes.Add(27, G27);

            // ------- Create Mcodes --------------//
            // Create insances of base mcode classes
            Mcode104 M104 = new Mcode104();
            Mcode106 M106 = new Mcode106();
            Mcode107 M107 = new Mcode107();
            Mcode140 M140 = new Mcode140();
            Mcode141 M141 = new Mcode141();
            Mcode142 M142 = new Mcode142();
            Mcode190 M190 = new Mcode190();
            Mcode191 M191 = new Mcode191();
            Mcode192 M192 = new Mcode192();
            Mcode900 M900 = new Mcode900();
            // Add base mcodes to dictionary
            mCodes.Add(104, M104);
            mCodes.Add(106, M106);
            mCodes.Add(107, M107);
            mCodes.Add(140, M140);
            mCodes.Add(141, M141);
            mCodes.Add(142, M142);
            mCodes.Add(190, M190);
            mCodes.Add(191, M191);
            mCodes.Add(192, M192);
            mCodes.Add(900, M900);
            // Create instances of machine specific mcode classes  
            Mcode420 M420 = new Mcode420(); //move to machine specific?
            Mcode255 M255 = new Mcode255(); //move to machine specific?
            // Add machine specific mcodes to dictionary
            mCodes.Add(420, M420);
            mCodes.Add(255, M255);

            // ------- Create Tcodes --------------//
            // Create insances of machine specific tcode classes
            Tcode0 T0 = new Tcode0();
            Tcode1 T1 = new Tcode1();
            // Add machine specific mcodes to dictionary
            tCodes.Add(0, T0);
            tCodes.Add(1, T1);

            // ----------- Peripheral Mcode register dictionary -----------// 
            // Create and store registers
            int[] m140Registers = new int[] { M140.RequestReg, M140.SetReg };
            int[] m141Registers = new int[] { M141.RequestReg, M141.SetReg };
            int[] m142Registers = new int[] { M142.RequestReg, M142.SetReg };
            int[] m190Registers = new int[] { M190.RequestReg, M190.SetReg };
            int[] m191Registers = new int[] { M191.RequestReg, M191.SetReg };
            int[] m192Registers = new int[] { M192.RequestReg, M192.SetReg };

            // Add registers to dictionary
            Dictionary<int, int[]> peripheralMcodeRegisters = new Dictionary<int, int[]>();  // Make sure Iproduct is linked to this some way. Alexi
            peripheralMcodeRegisters.Add(140, m140Registers);
            peripheralMcodeRegisters.Add(141, m141Registers);
            peripheralMcodeRegisters.Add(142, m142Registers);
            peripheralMcodeRegisters.Add(190, m190Registers);
            peripheralMcodeRegisters.Add(191, m191Registers);
            peripheralMcodeRegisters.Add(192, m192Registers);
        }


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
