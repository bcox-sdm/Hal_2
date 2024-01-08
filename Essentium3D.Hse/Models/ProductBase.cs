using Common;
using Common.Events;
using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Features;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Logger = Common.Logger;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Base implementation commont to both single and dual head hse products. i.e. dualHeadHse should also derive from hseBase
    /// </summary>
    public abstract class ProductBase : DeviceBase, IBuilder, IProductBase, IMachineStatus, IDescribe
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

        protected List<AgitoToolheadBase> _toolHeads = new List<AgitoToolheadBase>();
        protected Register _enableDynamicJogLimits;
        protected Register _safeToolHeadDistance;
        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected AgitoToolheadBase _currentToolhead => _toolHeads[ActiveToolHeadId];

        #endregion Members

        #region Properties

        public List<IToolhead> ToolHeads => _toolHeads.ToList<IToolhead>();

        public IToolhead CurrentToolHead => _currentToolhead;

        public double Feedrate => GetFeedRate();

        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        protected List<Controller> Controllers { get; set; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CncSettingsCommon CncSettings { get; set; }

        /// <summary>
        /// AgitoParameters
        /// </summary>
        public AgitoSettings AgitoSettings { get; set; }

        /// <summary>
        /// UserParameters
        /// </summary>
        public UserSettingsCommon UserSettings { get; set; }

        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public IBedSettings BedSettings { get; set; }

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolStatus> ToolHeadStatusList { get; protected set; } = new List<IToolStatus>();

        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICncStatus CNCStatus { get; protected set; }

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
        protected AgitoMainAxis Z0 { get; set; }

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
        protected AgitoToolheadBase T0 { get; set; }
        /// <summary>
        /// Agito Controller #0
        /// </summary>

        public Controller Controller101 { get; set; }

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        protected List<Axis> Controller101Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        protected Messenger Messenger101 { get; set; }

        /// <summary>
        /// List of axes for axis calibration
        /// </summary>
        protected List<AgitoMainAxis> CalibrationAxes { get; set; }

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

        public double XYDistance { get => UserSettings.XYDistance; set => UserSettings.XYDistance = value; }

        public double ZDistance { get => UserSettings.ZDistance; set => UserSettings.ZDistance = value; }

        public double EDistance { get => UserSettings.EDistance; set => UserSettings.EDistance = value; }

        public double XYSpeed { get => UserSettings.XYSpeed; set => UserSettings.XYSpeed = value; }

        public double ZSpeed { get => UserSettings.ZSpeed; set => UserSettings.ZSpeed = value; }

        public double ESpeed { get => UserSettings.ESpeed; set => UserSettings.ESpeed = value; }

        public int ActiveToolHeadId { get; set; }
        public SwapToolheadMode ActiveToolHeadMode { get; set; }

        private bool _IsAborted;
        public bool IsAborted
        {
            get { return _IsAborted; }
            set
            {
                if (_IsAborted != value)
                {
                    _IsAborted = value;
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = value }));
                }
            }
        }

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
                var connected = true;
                Controllers.ForEach(c => connected &= c.IsConnected);
                return connected;
            }
        }

        public bool IsCnCRunning => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;

        public bool IsCNCPaused => Controller101.CNCA.IsPaused;

        public virtual bool IsHoming
        {
            get
            {
                var isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);

                return isHoming;
            }
        }

        public virtual bool IsHomeSuccessful => _toolHeads.All(t => t.IsHomeSuccessful);
        //{
        //    get
        //    {
        //        var isHomeSuccessful = true;
        //        _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);

        //        return isHomeSuccessful;
        //    }
        //}

        #endregion Properties

        #region Constructor

        public ProductBase()
        {

        }

        #endregion Constructor

        #region Events

        public static void Messenger101_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        #endregion Events

        #region Methods

        #region Public
        public abstract void StartStatusMonitor();
        public abstract void StopStatusMonitor();

        public abstract Dictionary<string, Version> GetVersions();

        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            try
            {
                // JJF -- wrap in try/catch just for debugging 
                CreateParameters();
                CreateCommunicationPorts();
                CreateAxes();
                CreateAxesList();
                CreateControllers();
                CreateCncAxes();
                CreatePeripherals();
                CreateToolHead();
                CreateGcodes();
                CreateStatus();
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
        public abstract void CreateParameters();

        /// <summary>
        /// Create status
        /// </summary>
        public abstract void CreateStatus();

        public abstract void CreateGcodes();

        public abstract void SetHomePositions();

        /// <summary>
        /// Download Configurations, Enable High Voltage, then Commutates Axes
        /// </summary>
        public void PrepareMachine()
        {
            var downloaded = DownloadConfigurations();
            var enabled = EnableHighVoltage();

            if (enabled)
            {
                var commutated = CommutateMainAxes();
            }
        }

        public abstract bool EnableHighVoltage();

        public abstract bool CommutateMainAxes();

        public abstract bool DownloadConfigurations();

        public abstract void Recover();

        public abstract void ResetLatchedErrors();

        private double GetFeedRate()
        {
            if (IsCnCRunning)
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

        public abstract bool HomeAll();

        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
        {
            // Alexie - Need to make a change to .MinPositionLimit (and max) those properties read/write from the controller
            //          They do not actually return the config values. 

            foreach (var th in _toolHeads)
            {
                if (th.ID == 0)
                {
                    th.X.SetPositionLimits((th.X as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.X as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                    th.Y.SetPositionLimits((th.Y as AgitoMainAxis).InitialConfiguration.MinPositionLimit, (th.Y as AgitoMainAxis).InitialConfiguration.MaxPositionLimit);
                }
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
            double zLimitOffset = 0;
            double zBedMinPosition = 0;
            List<double> thZOffsets = new List<double>();

            // Get list of toolhead Z offsets. 
            ToolHeads.ForEach(th => thZOffsets.Add(th.Offsets[2]));

            if (inPrint)
            {

                zLimitOffset = thZOffsets.Min();
                zBedMinPosition = BedSettings.MinPositionOnPrint;
            }
            else
            {

                zLimitOffset = thZOffsets.Max();
                zBedMinPosition = BedSettings.MinPositionOnNonPrint;
            }

            //Z0.Disable();
            Z0.SetPositionLimits(zBedMinPosition + zLimitOffset, ToolHeads[0].Z.HomePosition + zLimitOffset);
            //Z0.Enable();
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
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? ZSpeed : distances.ZSpeed);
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
        public abstract void Connect();

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public virtual void Disconnect()
        {
            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.Disconnect();
            }
        }

        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public abstract void CheckSystem();

        /// <summary>
        /// Reset all axes
        /// </summary>
        public virtual void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = Heaters.Select(h => h.IsEnabled).ToList();
            Heaters.ForEach(a => a.Reset());
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                if (!b)
                {
                    agitoHeater.Enable = false;
                }
            }
        }

        public virtual bool GetAxisFault()
        {

            bool axisFault = MainAxes.Any(a => !a.NoFault);
            bool heaterFault = Heaters.Any(a => !a.NoFault);
            
            return axisFault || heaterFault;
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #endregion Methods

        #region Nested


        #endregion Nested

        public virtual string Describe(string preface = "") { return $"{preface} ProductBase"; }

    }
}
