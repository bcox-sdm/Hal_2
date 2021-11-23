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
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class SingleHeadHseBase : HseBase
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

        #region IMPORTED FROM HSE_BASE


        #region FOR PRODUCTS WITH SYNC BED 

        public SyncBedParametersType SyncBedParameters { get; set; }
        /// <summary>
        /// BedStatus
        /// </summary>
        public ISyncBedStatus BedStatus { get; private set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z2 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z3 { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        #endregion FOR PRODUCTS WITH SYNC BED 

        //TODO: JM: Change to List of Controllers, List of Controllers Axes and List of Messengers

        /// <summary>
        /// Agito Controller #2
        /// </summary>
        internal Controller Controller103 { get; set; }

        /// <summary>
        /// Controller #2 contains the auxiliary Z axes and the Heater
        /// </summary>
        internal List<Axis> Controller103Axes { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #2
        /// </summary>
        internal Messenger Messenger103 { get; set; }

        public static void Messenger103_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_103: {error}");
            Logger.WriteLine("-----------------------------");

        }

        // TODO: Replace with Alexis new Mcode list
        /// <summary>
        /// MiscStatus
        /// </summary>
        public IMiscStatus MiscStatus { get; private set; }

        #region HSE 280 Peripherals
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
        #endregion HSE 280 Peripherals


        #region Feature Parameters
        private BeastModeParametersType BeastModeParameters { get; set; }
        public CalibrationParametersType CalibrationParameters { get; set; }
        public BedMappingParametersType BedMappingParameters { get; set; }
        public BedMapResultsType BedMapResults { get; set; }
        public BedLevelPointsType BedLevelPoints { get; set; }

        #endregion


        #endregion IMPORTED FROM HSE_BASE


        #region Members

        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected AgitoToolhead _currentToolhead => _toolHeads[ActiveToolHeadId];
        protected ManualResetEvent _mreCalibration = new ManualResetEvent(true);
        protected Stopwatch _trendStopWatch = new Stopwatch();
        protected GcodeSegmentStreamer _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;

        #endregion Members

        #region Properties

        public double XYDistance { get => UserParameters.XYDistance; set => UserParameters.XYDistance = value; }

        public double ZDistance { get => UserParameters.ZDistance; set => UserParameters.ZDistance = value; }

        public double EDistance { get => UserParameters.EDistance; set => UserParameters.EDistance = value; }

        public double XYSpeed { get => UserParameters.XYSpeed; set => UserParameters.XYSpeed = value; }

        public double ZSpeed { get => UserParameters.ZSpeed; set => UserParameters.ZSpeed = value; }

        public double ESpeed { get => UserParameters.ESpeed; set => UserParameters.ESpeed = value; }

        public int ActiveToolHeadId { get; set; }

        public bool IsSynchronized => Messenger103.GetRegister<bool>(Controller102_Registers.AXES_SYNCHRONIZE_Z);

        public bool up101Done { get; internal set; }

        public bool up103Done { get; internal set; }

        public string FileDirectory { get; set; }

        public string FileName { get; set; }

        public IToolHeadHSE CurrentToolHead => _currentToolhead;

        public double TopoDisipationDistance { get => BedMapParameters.ZTopoDisipationPos; set => BedFindParameters.ZTopoDisipationPos = value; }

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

        public bool IsHoming
        {
            get
            {
                bool isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);
                SynchronizedAxes.ForEach(a => isHoming |= a.IsHomeInProgress);
                return isHoming;
            }
        }

        public bool IsHomeSuccessful
        {
            get
            {
                bool isHomeSuccessful = true;
                _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);
                SynchronizedAxes.ForEach(a => isHomeSuccessful &= a.IsHomeSuccesful);
                return isHomeSuccessful;
            }
        }

        public bool IsAborted { get; protected set; }

        public bool IsChecking { get; protected set; }

        public bool IsABLActive { get; protected set; }

        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(Controller101_Registers.TOUCH_DONE_CAL);

        public double PrintProgress
        {
            get
            {
                if (_gcodeTotal == 0)
                {
                    return 0.0;
                }
                return _gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value) / (double)_gcodeTotal * 100.0;
            }
        }

        public bool IsCommutating
        {
            get
            {
                bool isCommutating = false;
                _toolHeads.ForEach(t => isCommutating |= t.IsCommutating);
                SynchronizedAxes.ForEach(a => isCommutating |= a.IsCommutating);
                return isCommutating;
            }
        }

        public double SafeToolHeadDistance
        {
            get => Messenger101.GetRegister<double>(_safeToolHeadDistance.ToString());
            set
            {
                Messenger101.SetRegister<double>(_safeToolHeadDistance.ToString(), value);
            }
        }

        public bool EnableDynamicJogLimits
        {
            get => Messenger101.GetRegister<bool>(_enableDynamicJogLimits.ToString());
            set
            {
                Messenger101.SetRegister<bool>(_enableDynamicJogLimits.ToString(), value);
            }
        }

        public bool IsPrintPaused
        {
            get => Messenger101.GetRegister<bool>(Controller101_Registers.PRINT_PAUSED);
            set => Messenger101.SetRegister<bool>(Controller101_Registers.PRINT_PAUSED, value);
        }

        /// <summary>
        /// If true, controller has not restarted since last set
        /// Requires manual setting in state machine
        /// </summary>
        public bool GoodStateFlag
        {
            get => Messenger101.GetRegister<bool>(Controller101_Registers.GOOD_STATE_FLAG);
            set => Messenger101.SetRegister<bool>(Controller101_Registers.GOOD_STATE_FLAG, value);
        }

        public ON_OFF StepMode
        {
            get { return Controller101.CNCA.StepMode; }
            set { Controller101.CNCA.StepMode = value; }

        }

        public int FeedrateOverride
        {
            get { return Controller101.CNCA.SpeedPercents; }
            set { Controller101.CNCA.SpeedPercents = value; }

        }

        public double Feedrate => GetFeedRate();

        /// <summary>
        /// Gets/Sets the active head to the user program. 
        /// Register is only used in TCommand so far. Used for hozzle CTE
        /// </summary>
        public int ActiveHeadUp
        {
            get => Controller101.GetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD);
            set => Controller101.SetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD, value);
        }

        public double DynamicZOffset
        {
            get => _currentToolhead._z.ConvertToUserUnits(Controller101.GetRegister<int>(Controller101_Registers.USER_Z_OFFSET));
            set => Controller101.SetRegister<int>(Controller101_Registers.USER_Z_OFFSET, _currentToolhead._z.ConvertToCounts(value));
        }

        public TopoState TopoEnable
        {
            get => GetTopoState();
            set => SetTopoState(value);
        }

        public bool MCodeBedRequest
        {
            get => MiscStatus.MCodeBedRequest.Value;
            set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_BED, value);
        }

        public int MCodeBedSetpoint => MiscStatus.MCodeBedSetPoint.Value;

        public bool MCodeIR1Request
        {
            get => MiscStatus.MCodeIR1Request.Value;
            set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR1, value);
        }

        public int MCodeIR1Setpoint => MiscStatus.MCodeIR1SetPoint.Value;

        public bool MCodeIR2Request
        {
            get => MiscStatus.MCodeIR2Request.Value;
            set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR2, value);
        }

        public int MCodeIR2Setpoint => MiscStatus.MCodeIR2SetPoint.Value;

        public bool MCodeFFRequest
        {
            get => MiscStatus.MCodeFFRequest.Value;
            set => Controller101.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_FF, value);
        }

        public int MCodeFFSetpoint => MiscStatus.MCodeFFSetPoint.Value;

        public int MCodeFFPotSetpoint => MiscStatus.MCodeFFPotSetPoint.Value;

        public double CalibrationMinZ
        {
            get => Z1.ConvertToUserUnits(Controller101.GetRegister<int>(Controller101_Registers.MIN_Z_CAL));
            set => Controller101.SetRegister(Controller101_Registers.MIN_Z_CAL, Z1.ConvertToCounts(value));
        }

        /// <summary>
        /// Returns which sensor was activaded
        /// </summary>
        public double CalibrationProbeSource => Z1.ConvertToUserUnits(Controller101.GetRegister<int>(Controller101_Registers.PROBE_SOURCE_CAL));

        public List<IToolHeadHSE> ToolHeads => _toolHeads.ToList<IToolHeadHSE>();

        #endregion Properties

        #region Constructor

        public SingleHeadHseBase()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        public void CloseSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelayClose.Set(true);
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelayClose.Set(false);
        }

        public void OpenSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelayOpen.Set(true);
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelayOpen.Set(false);
        }

        /// <summary>
        /// Sets the Feedrate Override for the CNC motion
        /// </summary>
        /// <param name="feedrateOverride"> In Percentage </param>
        public void SetFeedRateOverride(int feedrateOverride)
        {
            Controller101.CNCA.SpeedPercents = feedrateOverride;
        }

        public void AbortAll()
        {
            IsAborted = true;
            AbortCalibrationRoutine();
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
            if (!IsSynchronized)
            {
                SyncAxes_Abort();
            }
            TopoEnable = TopoState.DisableHead;
        }

        public void StopAll()
        {
            MainAxes.ForEach(a => a.Stop());
            Extruders.ForEach(e => e.Stop());
        }

        /// <summary>
        /// Connect to control system
        /// </summary>
        public void Connect()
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
            StatusHandler.Stop();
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
        public void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = StatusHandler.ToolHeadStatusList.Select(th => th.HEnable.Value == ON_OFF.ON).ToList();
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                agitoHeater.Reset();
                if (!b)
                {
                    agitoHeater.Disable();
                }
            }

            SyncAxes_Reset();
        }

        #region Synchronize Axes Methods

        public void SyncAxes_Enable()
        {
            Controller103.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Disable()

        {
            Controller103.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
            Logger.WriteLine($"Disabling Sync Axes...");
            SyncAxes_WaitDeSync();
        }

        /// <summary>
        ///
        /// </summary>
        public void SyncAxes_Home()
        {
            Controller103.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_HOME_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Commands a reset to the Synchronized axes, after reset axis will be in sync mode.
        /// </summary>
        public void SyncAxes_Reset()
        {
            Controller103.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_RESET_Z}", ON_OFF.ON);
            //TODO: Remove while loop
            Logger.WriteLine($"Resetting Sync Axes...");
            Task task = Task.Run(() =>
            {
                while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir) | Controller103.GetRegister<bool>($"{Controller102_Registers.AXES_RESET_Z}"))
                {
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((SyncBedParameters.TimeOut_ResetAxis))))
                return;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, "SyncAxes Reset", "Timeout"));
                return;
            }
        }

        /// <summary>
        /// Commands the offsets to the Synchronized Z Axis
        /// </summary>
        /// <param name="z2Offset"> In User Units (mm) </param>
        /// <param name="z3Offset"> In User Units (mm) </param>
        public void SyncAxes_SetOffsets(double z2Offset, double z3Offset)
        {
            //TODO: Replace for configuration files
            Controller103.SetRegister<int>(Controller102_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(z2Offset));
            Controller103.SetRegister<int>(Controller102_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(z3Offset));
            Logger.WriteLine($"Applying Sync Axes Offsets...");
            while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir))
            {
                Thread.Sleep(500);
            }
        }

        public void SyncAxes_Abort()
        {
            if (Controller103.GetRegister<bool>(Controller102_Registers.AXES_HOME_Z))
                SynchronizedAxes.ForEach(a => a.Abort());
            Controller103.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_ABORT_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Returns true if Timeout error
        /// </summary>
        internal bool SyncAxes_WaitDeSync()
        {
            Task task = Task.Run(() =>
            {
                while (IsSynchronized)
                {
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((SyncBedParameters.TimeOut_Desync))))
                return false;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, "SyncAxes Wait_Desync", "Timeout"));
                return true;
            }
        }

        #endregion Synchronize Axes Methods

        private Stopwatch trendStopWatch = new Stopwatch();


        public dynamic GetStatus()
        {


            IHSE280_StatusHandler status = StatusHandler;
            IToolHeadStatus statusToolHead = StatusHandler.ToolHeadStatusList[ActiveToolHeadId];
            ICNCStatus statusCNC = StatusHandler.CNCStatus;
            ISyncBedStatus statusBed = StatusHandler.BedStatus;

            // start stopwatch on first poll
            if (!trendStopWatch.IsRunning)
                trendStopWatch.Start();

            long ts = trendStopWatch.ElapsedTicks;
            PrinterStatus im = new PrinterStatus()
            {
                lightOnOff = false,
                AbIndex = 0,
                AblTouchSensor = statusToolHead.TouchSensor.Value,
                ActiveAblDone = false, // TODO: need to pull out abl completion via z offsets or flag
                ActiveTouchDone = false, // TODO: so we don't have to wait, needs to be implemented as it's own method or state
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
                DemandPathVelocity = statusCNC.FeedRate.Value,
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
                MidasVersion = $"Agito HAL {FileVersionInfo.GetVersionInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).ProductVersion ?? ""}",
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
                    ExtrucionCompensation = statusToolHead.KValue.Value,
                    ExtrucionMultiplier = 1,
                    LayerCorrectionAmount = 0.05,
                    ParkPositionE = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.E],
                    ParkPositionX = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                    ParkPositionY = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                    ParkPositionZ = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z],
                    StandByTempetureBed = 60,
                    StandByTempetureH1 = UserParameters.ToolheadStandbyTemps[ActiveToolHeadId],
                    StandByTempetureIR1 = 20,
                    StandByTempetureIR2 = 20,
                    UtilityPositionX =_currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.X],
                    UtilityPositionY =_currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Y],
                    UtilityPositionZ =_currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Z],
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

            return im;
        }

        public void Halt()
        {
            MainAxes.ForEach(a => a.Stop());
        }

        public bool HomeAll()
        {
            int i = 0;

            TopoEnable = TopoState.Disabled;

            if (!IsSynchronized)
            {
                string location = "Homing";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return false;
            }

            EnableDynamicJogLimits = false;
            bool syncedHomeFlag = false;
            if (!SyncBedParameters.SkipSyncedHome)
            {
                _mreCalibration.Set();

                Z1.SetPositionLimits(0, 10000);
                if (_mreCalibration.WaitOne(100) == false)
                {
                    return false;
                }

                //Synced motion down to first home flag.

                bool z1HomeFlagStatus = Z1.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    syncedHomeFlag = true;
                else
                    Z1.JogVelocity(Directions.POSITIVE, SyncBedParameters.SyncHomeSpeed);

                while (Z1.IsInMotion)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                    {
                        return false;
                    }

                    z1HomeFlagStatus = Z1.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);

                    i = (i + 1) % 20;
                    if (i == 0)
                    {
                        Logger.WriteLine("Z1 Flag Status: " + z1HomeFlagStatus.ToString());
                        Logger.WriteLine("Z2 Flag Status: " + z2HomeFlagStatus.ToString());
                        Logger.WriteLine("Z3 Flag Status: " + z3HomeFlagStatus.ToString());
                    }

                    if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    {
                        Logger.WriteLine("Hit flag, Stopped");
                        syncedHomeFlag = true;
                        Z1.Stop();
                        while (Z1.IsInMotion)
                        {
                            i = (i + 1) % 20;
                            if (i == 0)
                            {
                                Logger.WriteLine("Waiting for Z to stop");
                            }

                            if (_mreCalibration.WaitOne(100) == false)
                            {
                                return false;
                            }
                        }
                        if (_mreCalibration.WaitOne(100) == false)
                        {
                            return false;
                        }
                    }
                }
                if (_mreCalibration.WaitOne(100) == false)
                {
                    return false;
                }
            }

            // Skip de-synced homing if synced homing was never succesful and we ran synced homing.
            if (syncedHomeFlag == false && !SyncBedParameters.SkipSyncedHome)
            {
                string message = "Error on Synced Homing. Home did not complete Homing.";
                Logger.WriteLine(message);
                return false;
            }

            Logger.WriteLine("Starting De-synced homing sequence.");
            // De-Synced homing routine.
            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Disable();
            SyncAxes_Home();
            Z1.Home();

            // If we skip the synced home, wait so that the Z axis can move down before starting to home other axes.
            if (SyncBedParameters.SkipSyncedHome)
                Thread.Sleep(BedParameters.HomeWait);

            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (axis == Z1)
                {
                    continue;
                }
                axis.Home();
            }

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion || Z2.IsInMotion || Z3.IsInMotion)
            {
                i = (i + 1) % 20;
                if (i == 0)
                {
                    Logger.WriteLine("Waiting for axes to stop");
                }
                if (_mreCalibration.WaitOne(100) == false)
                {
                    HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
                    return false;
                }
            }

            if (_mreCalibration.WaitOne(100) == false)
            {
                HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
                return false;
            }


            // If home is not succesful, make sure to reset sync the Z axes to avoid tilt.
            SyncAxes_Reset();
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;

            // This sets the max limit to the home position + offset, no matter the max limit was before. 
            // - Protects against not being able to complete a home sequence if someone messed up the z max limit value. 
            BedParameters.MaxLimit = Math.Round(BedParameters.HomePosition + BedParameters.MaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.
                                                                                                             // serialize JSON directly to a file
            string bedParamsPath = $"{configFilePath}{HSEFileNames.BED_PARAMS}";
            File.WriteAllText(bedParamsPath, JsonConvert.SerializeObject(BedParameters, Formatting.Indented));

            SetDefaultLimits();

            EnableDynamicJogLimits = true;

            // If home is successful and we get to the end of the routine, return true.
            return IsHomeSuccessful;
        }

        /// <summary>
        /// Set Current Positions with preloaded home values
        /// !!Pending to Load Home Positions from config file
        /// </summary>
        public void SetHomePositions()
        {

            //Reload BedParameters in case ABL was performed already
            ReloadBedParameters();

            //Set Limits
            SetDefaultLimits();

            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.Disable();
                th._y.Disable();
                th._x.SetPosition(th.X.HomePosition);
                th._y.SetPosition(th.Y.HomePosition);
                th._x.Enable();
                th._y.Enable();
            }

            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Disable();

            // Disable motors so SetPosition behaves well
            Z1.Disable();
            Z2.Disable();
            Z3.Disable();

            Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
            Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);

            //Set home positions
            Z1.SetPosition(BedParameters.HomePosition);
            Z2.SetPosition(BedParameters.HomePosition);
            Z3.SetPosition(BedParameters.HomePosition);

            // Re-enable everything for sync
            Z1.Enable();
            Z2.Enable();
            Z3.Enable();

            SyncAxes_Reset();
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_SetOffsets(SyncBedParameters.PhaseZ2, SyncBedParameters.PhaseZ3);
        }

        /// <summary>
        /// Set z limits to hozzle with max offset if in print, this way both heads print.
        /// Set z limits to hozzle with min offset otherwise, this way you can not jog into either hozzle.
        /// </summary>
        /// <param name="inPrint"></param>
        public void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset;
            if (inPrint)
                zLimitOffset = Math.Min(_toolHeads[0].Offsets[2], _toolHeads[1].Offsets[2]);
            else
                zLimitOffset = Math.Max(_toolHeads[0].Offsets[2], _toolHeads[1].Offsets[2]);

            Z1.Disable();
            Z1.SetPositionLimits(BedParameters.MinLimit + zLimitOffset, BedParameters.MaxLimit);
            Z1.Enable();
        }
        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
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

        public void EnableAll()
        {
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
            Heaters.ForEach(h => h.Enable());
            SyncAxes_Reset();
        }

        public bool IsJogging(HSE_AxisID axisId)
        {
            return GetAxisByAxisId(axisId).IsInMotion;
        }

        public void MoveToPoint(double x, double y, double z, bool safeZFirst = false)
        {

            EnableDynamicJogLimits = true;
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

            EnableDynamicJogLimits = true;
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? this.ZSpeed : distances.ZSpeed);
        }

        public void Jog(HSE_AxisID id, JogType jogType, Directions direction)
        {

            EnableDynamicJogLimits = true;
            Axis axis = this.GetAxisByAxisId(id);
            double distance, speed;
            switch (id)
            {
                case HSE_AxisID.X0:
                case HSE_AxisID.Y0:
                case HSE_AxisID.X1:
                case HSE_AxisID.Y1:
                    distance = XYDistance;
                    speed = XYSpeed;
                    break;

                case HSE_AxisID.E0:
                case HSE_AxisID.E1:
                    distance = EDistance;
                    speed = ESpeed;
                    break;

                case HSE_AxisID.Z1:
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

        private Axis GetAxisByAxisId(HSE_AxisID axisId)
        {
            // Modifying to be

            Axis axis = MainAxes.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                axis = Extruders.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                throw new HALException($"{axisId} is not declared in product");
            return axis;
        }

        public void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
            SyncAxes_Disable();
        }

        public virtual void Park(ParkOptions parkOption = ParkOptions.Purge, bool retractExtruder = false)
        {

            EnableDynamicJogLimits = true;
            double X = _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.X];
            double Y = _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.Y];
            double Z = _currentToolhead._z.Position + _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.Z];

            if (retractExtruder)
            {
                double eSpeed = _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.ESpeed];
                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE,
                    CurrentToolHead.ParkParameters[parkOption][(int)ParkArgs.E], eSpeed);
            }

            double prevXYSpeed = XYSpeed;
            double prevZSpeed = ZSpeed;
            XYSpeed = _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.XYSpeed];
            ZSpeed = _currentToolhead.ParkParameters[parkOption][(int)ParkArgs.ZSpeed];
            MoveToPoint(X, Y, Z, true);
            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;
        }

        public void RecoverMachine()
        {
            IsChecking = true;
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            SyncAxes_Reset();
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
            IsChecking = false;
        }

        public void PrepareMachine()
        {
            IsChecking = true;
            Logger.WriteLine("Start Prepare Machine Routine");
            Logger.WriteLine("Downloading Parameters..");
            MainAxes.ForEach(a => a.Disable());
            MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            MainAxes.ForEach(a => a.Acceleration = (a.InitialConfiguration.MaxAcceleration));
            MainAxes.ForEach(a => a.Deceleration = (a.InitialConfiguration.MaxAcceleration));
            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Abort();
            //Wait For SyncAxes Desync
            if (SyncAxes_WaitDeSync())
            {
                return;
            }
            _toolHeads.ForEach(th => th.ConfigureRTD());
            SynchronizedAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            SynchronizedAxes.ForEach(a =>
            {
                a.Acceleration = (a.InitialConfiguration.MaxAcceleration);
                a.Deceleration = (a.InitialConfiguration.MaxAcceleration);
            }
            );
            SyncAxes_Disable();

            SetDefaultLimits();
            SafeToolHeadDistance = CNCParameters.ToolHeadSafeDistance;
            EnableDynamicJogLimits = true;
            // Close all relays
            Logger.WriteLine("Resetting Hozzle Safety Relay...");
            _toolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelayClose.Set(true);
                Thread.Sleep(100);
                t.HozzleSafetyRelayClose.Set(false);
            });

            _toolHeads.ForEach(t =>
            {
                Controller101.SetRegister<int>(t.Reg_HozzleCTE_Num.ToString(), Z1.ConvertToCounts(t.Configuration.Hozzle_CTE_Num)); // Convert only the numerator to counts.
                Controller101.SetRegister<int>(t.Reg_HozzleCTE_Den.ToString(), (t.Configuration.Hozzle_CTE_Den));

            });
            // Close all relays
            Logger.WriteLine("Recovering Standby Machine Status...");
            RecoverMachine();
            IsChecking = false;

            Messenger101.SetRegister<bool>(Controller101_Registers.BM_ENABLE_E0, BeastModeParameters.EnableBeastModeExtrusion);
            Messenger101.SetRegister<bool>(Controller101_Registers.BM_ENABLE_E1, BeastModeParameters.EnableBeastModeExtrusion);

            string bmEnable = BeastModeParameters.EnableBeastModeExtrusion ? "Enabled" : "Disabled";
            Logger.WriteLine($"Best Mode Extrusion: {bmEnable}");

            Logger.WriteLine("Done Prepare Machine Routine");
        }

        public void SetHeaterTemp(double temp)
        {
            _currentToolhead.Heater.SetTemp(temp);
        }

        public double GetHeaterTemp(int toolHead)
        {
            if (_toolHeads.Count > toolHead)
            {
                return _toolHeads[toolHead].Heater.GetTemp();
            }
            return 0.0;
        }

        public bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false)
        {
            // default to active toolhead
            toolhead = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;
            double standbyTemp = UserParameters.ToolheadStandbyTemps[toolhead];

            double temp = ToolHeads[toolhead].Heater.GetTemp();
            double setpoint = ToolHeads[toolhead].Heater.GetSetPoint();

            if (waitCheckCooldown)
            {
                // special case for setpoints that are below temperatures that can be cooled easily
                if (setpoint < 100)
                {
                    return temp < Math.Max(100, standbyTemp);
                }

                return Math.Abs((setpoint - temp)) <= (setpoint * (percentThreshold / 100.0));
            }
            else
            {
                return temp > (setpoint * (100 - percentThreshold) / 100);
            }


        }

        public void StopAxis(HSE_AxisID axisId)
        {
            Axis axis = GetAxisByAxisId(axisId);
            axis.Stop();
        }

        public void SetStandbyTemp(double temp)
        {
            UserParameters.ToolheadStandbyTemps[(int)_currentToolhead.ID] = temp;

        }

        public Axis GetToolHeadAxis(string axis, int toolId)
        {
            return _toolHeads[toolId].GetAxisByKey(axis[0]);
        }

        /*
        public string ReportAxisError()
        {
            StringBuilder sb = new StringBuilder();
            int initialLength = sb.Length;
            sb.AppendLine("Summary of Axes Errors:");
            foreach (var axis in from Axis axis in MainAxes.Concat(SynchronizedAxes).ToList()
                                 where axis.ConFlt != ConFlt.NO_FAULT
                                 select axis)
            {
                sb.AppendLine($"{axis.CNCName} error: {axis.ConFlt}");
            }
            if (sb.Length == initialLength)
                sb.AppendLine("No Errors!");
            return sb.ToString();
        }
        */

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public void StartRefreshData(int refreshRate = 0)
        {
            StatusHandler.Start();
            HAL_EventHandler.Start();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopRefreshData()
        {
            StatusHandler.Stop();
            HAL_EventHandler.Stop();
        }

        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controller101.AxesError | Controller103.AxesError;

        public string ReportPrintProgress()
        {
            return $"Printing Segment: {StatusHandler.CNCStatus.InMotionId.RawValue} / " +
                   $"Last Loaded Segment {StatusHandler.CNCStatus.LastInBufferId.RawValue} :: " +
                   $"Printing Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(StatusHandler.CNCStatus.InMotionId.RawValue)} / " +
                   $"Last Load Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(StatusHandler.CNCStatus.LastInBufferId.RawValue)} / " +
                   $"Total Gcode {_gcodeTotal}";
        }

        public string ReportExtruderRegisters(int extruderId = 0)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"UserMode: {Extruders[extruderId].UserMode} | ");
            sb.Append($"IsInMotion: {Extruders[extruderId].IsInMotion} | ");
            sb.Append($"MotionMode: {(MotionModeType)Extruders[extruderId].MotionMode} | ");
            sb.Append($"Sync_Enabled: {Controller101.GetRegister<int>(Extruders[extruderId].CncSynchronizationEnabled.ToString())} | ");
            sb.Append($"Ratio: {Controller101.GetRegister<int>(Extruders[extruderId].CncRatio.ToString())} | ");
            sb.Append($"kValue: {Controller101.GetRegister<int>(Extruders[extruderId].CncKValue.ToString())} | ");
            sb.Append($"Speed: { Extruders[extruderId].Velocity} |");
            if (extruderId == 0)
                sb.Append($"prevCNCVel: {Controller101.GetRegister<int>(Controller101_Registers.PREVIOUS_CNC_VELOCITY_E0)}");
            else
                sb.Append($"prevCNCVel: {Controller101.GetRegister<int>(Controller101_Registers.PREVIOUS_CNC_VELOCITY_E1)}");
            return sb.ToString();
        }

        public void DisableHeater()
        {
            _currentToolhead.Heater.Disable();
        }

        public void EnableHeater()
        {
            _currentToolhead.Heater.Enable();
        }


        public void ResetLatchedErrors()
        {
            IsAborted = false;
            //foreach (var axis in from Controller cntrl in Controllers
            //                     from Axis axis in cntrl.AxesList
            //                     select axis)
            //{
            //    axis.ClearErrors();
            //}
            HAL_EventHandler.ClearLatchedErrors();
        }

        public double GetHeaterSetPoint(int toolHead)
        {
            if (_toolHeads.Count > toolHead)
            {
                return _toolHeads[toolHead].Heater.GetSetPoint();

            }
            return 0.0;
        }

        public void ResetControllerPrograms()
        {
            foreach (Controller cntr in Controllers)
            {
                cntr.UPManager.HaltAll();
                cntr.UPManager.ResetAll();
                cntr.UPManager.RunMainTask();
            }
            Task task = Task.Run(() =>
            {
                while (Controllers.Any(c => c.UPManager.ProgStat[1] == Essentium3D.Agito.Domain.ThreadState.Halted))
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_ResetPrograms))))
            {
                SafeToolHeadDistance = CNCParameters.ToolHeadSafeDistance;
                EnableDynamicJogLimits = true;
                return;
            }
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.USER_PROGRAM_ERROR, "Reset Programs Timeout", "Timeout"));
                return;
            }

        }

        public void StartDataLogging()
        {
            ConfigureLogger(Controller101, isMainCNC: true);
            Controller101.DataLogger.LogFileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm")}_{Path.GetFileNameWithoutExtension(FileName)}_101.txt";
            Controller101.DataLogger.LogFilePath = LogDataFilePath;
            List<string> columnNames = new List<string> { "TimeStamp[sec]", "Logging ID",
                "X0_PosRef", "X0_Pos", "X0_VelRef", "X0_Vel", "X0_Current",
                "Y0_PosRef", "Y0_Pos", "Y0_VelRef", "Y0_Vel", "Y0_Current",
                "Z1_PosRef", "Z1_Pos", "Z1_VelRef", "Z1_Vel", "Z1_Current",
                "E0_PosRef", "E0_Pos", "E0_VelRef", "E0_Vel", "E0_Current",
                "X1_PosRef", "X1_Pos", "X1_VelRef", "X1_Vel", "X1_Current",
                "Y1_PosRef", "Y1_Pos", "Y1_VelRef", "Y1_Vel", "Y1_Current",
                "E1_PosRef", "E1_Pos", "E1_VelRef", "E1_Vel", "E1_Current",
                "H0_TempRef", "H0_Temp", "H1_TempRef", "H1_Temp", "CNC_SegmentID",};
            LoggerHeader loggerHeader = new LoggerHeader
            {
                ColumnNames = columnNames,
                Description = "This file contains Axis data of: X0/1, Y0/1, E0/1, Z1, H0/1, CNC Segment ID",
                FileName = FileName,
                MachineID = "000"
            };
            Controller101.DataLogger.StartUploadTimer(loggerHeader);

            ConfigureLogger(Controller103);
            Controller103.DataLogger.LogFileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm")}_{Path.GetFileNameWithoutExtension(FileName)}_103.txt";
            Controller103.DataLogger.LogFilePath = LogDataFilePath;
            columnNames = new List<string> { "TimeStamp[sec]", "Logging ID",
                "Z2_PosRef", "Z2_Pos", "Z2_VelRef", "Z2_Vel", "Z2_Current",
                "Z3_PosRef", "Z3_Pos", "Z3_VelRef", "Z3_Vel", "Z3_Current",
                "H0_PosRef", "H0_Pos", "H0_VelRef", "H0_Vel", "H0_Current",
                "H1_PosRef", "H1_Pos", "H1_VelRef", "H1_Vel", "H1_Current"};

            loggerHeader = new LoggerHeader
            {
                ColumnNames = columnNames,
                Description = "This file contains Axis data of: Z1, Z2, H0, H1",
                FileName = FileName,
                MachineID = "000"
            };
            Controller103.DataLogger.StartUploadTimer(loggerHeader);

        }

        public void StopDataLogging()
        {
            Controller101.DataLogger.StopUploadTimer();
            Controller103.DataLogger.StopUploadTimer();
        }

        public void OpenLatestDataLog()
        {
            Process.Start(UserParameters.DefaultTextEditor, $"{Controller101.DataLogger.LogFilePath}{Controller101.DataLogger.LogFileName}");
        }

        private void ConfigureLogger(Controller controller, bool isMainCNC = false)
        {
            controller.DataLogger.Gap = controller.InitialConfiguration.DataLoggerGap;
            controller.DataLogger.LogMode = controller.InitialConfiguration.DataLoggerMode;
            controller.DataLogger.UploadRefreshPeriod = controller.InitialConfiguration.UploadRefreshPeriod;
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);
            //TODO: Make logging configuration more interactive or configurable
            if (isMainCNC)
            {
                for (int i = 0; i < _toolHeads.Count; i++)
                {
                    AgitoToolhead toolhead = _toolHeads[i];
                    Register tempRef = null;
                    Register temp = null;
                    switch (toolhead.ID)
                    {
                        case HSE_ToolHeadID.T0:
                            tempRef = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H0);
                            temp = new Register(Controller101_Registers.TEMPERATURE_H0);
                            break;
                        case HSE_ToolHeadID.T1:
                            tempRef = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H1);
                            temp = new Register(Controller101_Registers.TEMPERATURE_H1);
                            break;
                        default:
                            break;
                    }
                    if (tempRef != null && temp != null)
                    {
                        controller.DataLogger.ConfigureLogDataEntry(toolhead._extruder, $"{tempRef.ArrayType}", isArray: true, tempRef.Index, 8, 2*i + 1);
                        controller.DataLogger.ConfigureLogDataEntry(toolhead._extruder, $"{temp.ArrayType}", isArray: true, temp.Index, 8, 2*i + 2);
                    }
                }
                // ADD CNC Segment ID
                controller.DataLogger.ConfigureLogDataEntry(_toolHeads[0]._x, $"CNCAStatus", isArray: true, index: 9, group: 8, 5);
            }
        }

        public void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            axes.AddRange(Controller101Axes);
            axes.AddRange(Controller103Axes);
            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }

        public void CommutateMainAxes(ComtMode mode)
        {
            this.HAL_EventHandler.DisableEvents |= HSE_Events.AXES_CRITICAL_ERRORS;
            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.CommutationMode = mode;
                th._x.StartCommutation();
                th._y.CommutationMode = mode;
                th._y.StartCommutation();
            }
            Logger.WriteLine($"Commutating XY Axes...");
            Task task = Task.Run(() =>
            {
                while (IsCommutating)
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_ResetPrograms))))
                return;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_NON_CRITICAL_ERROR, "Main Axis Commutation", "Timeout"));
            }
            this.HAL_EventHandler.DisableEvents &= ~HSE_Events.AXES_CRITICAL_ERRORS;

        }

        public bool up101Done { get; internal set; }
        public bool up103Done { get; internal set; }

        public void LoadUserProgram(string upPath101, string upPath103)
        {
            StopDataLogging();
            StopRefreshData();
            Controller101.UPManager.HaltAll();
            Controller103.UPManager.HaltAll();
            AbortAll();
            Controller101Axes.ForEach(a => a.Disable());
            Controller103Axes.ForEach(a => a.Disable());
            Thread.Sleep(1000);
            AbortAll();
            Controller101Axes.ForEach(a => a.Disable());
            Controller103Axes.ForEach(a => a.Disable());
            Thread.Sleep(4000);

            up101Done = false;
            up103Done = false;

            Controller101.LoadUserProgram(upPath101, onEnd: delegate (string s)
            {
                if (s == "")
                {
                    Controller101.UPManager.HaltAll();
                    Controller101.UPManager.ResetAll();
                    Controller101.UPManager.RunMainTask();
                    up101Done = true;
                }
                Logger.WriteLine($"UP Download 101 Done {s}");
            });

            Controller103.LoadUserProgram(upPath103, onEnd: delegate (string s)
            {
                if (s == "")
                {
                    Controller103.UPManager.HaltAll();
                    Controller103.UPManager.ResetAll();
                    Controller103.UPManager.RunMainTask();
                    up103Done = true;
                }
                Logger.WriteLine($"UP Download 103 Done {s}");
            });
        }

        public void SaveStandbyTemp(double temp, int toolhead = -1)
        {
            int id = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;

            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFileNames.USER_PARAMS}";

            UserParametersType userParameters = ConfigurationFileManager.LoadConfigurationFile<UserParametersType>(configPath);

            userParameters.ToolheadStandbyTemps[toolhead] = temp;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(userParameters, Formatting.Indented));
        }

        public void SavePark(int toolhead = -1)
        {
            int id = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;

            string configFile = id == 0 ? HSEFileNames.TOOLHEAD_0 : HSEFileNames.TOOLHEAD_1;

            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{configFile}";

            ToolHeadParametersType toolHeadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configPath);

            toolHeadConfig.ParkParameters = _toolHeads[id].ParkParameters;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(toolHeadConfig, Formatting.Indented));
        }

        public void Wipe(int toolhead)
        {
            var _converter = new AgitoConverter(_toolHeads, CNCParameters, BedParameters);

            var initialParkSegments = Utilities.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolhead], 100);
            initialParkSegments.AddRange(Utilities.GenerateParkSegments(ParkOptions.Purge, _toolHeads[toolhead], 100));
            var wipeSegments = Utilities.GenerateWipeSegments(2, new List<AgitoToolhead> { _toolHeads[toolhead] });
            var parkSegments = Utilities.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolhead]);
            parkSegments.AddRange(Utilities.GenerateParkSegments(ParkOptions.Purge, _toolHeads[toolhead]));

            Controller101.CNCB.PushMultipleSegments(initialParkSegments);
            Controller101.CNCB.PushMultipleSegments(_converter.CreateInitialConfigurations());
            Controller101.CNCB.PushMultipleSegments(wipeSegments);
            Controller101.CNCB.PushMultipleSegments(parkSegments);

            Controller101.CNCB.Start();
        }

        #endregion Public

        #region Protected

        /// <summary>
        /// Set all axes back to default axis limits
        /// restricted XY travel to prevent crossover and machine parameter Z1 values
        /// </summary>
        protected void SetDefaultLimits()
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

        #endregion Protected

        #region Private

        private TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(Controller101_Registers.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteLine("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }

        private void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 0);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 0);
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 1);
            }
        }

        private double GetFeedRate()
        {
            if (IsPrinting)
            {
                return Controller101.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller101.CNCA.DPosRef);
            }

            return _currentToolhead.Speed;
        }

        #endregion Private

        #endregion Methods
    }
}
