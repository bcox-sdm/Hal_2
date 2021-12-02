using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE : IAgitoProduct
    {
        #region Parameters

        public UserParametersType UserParameters { get; set; }
        public AgitoParametersType AgitoParameters { get; internal set; }
        public BedParametersType BedParameters { get; set; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CNCParametersType CNCParameters { get; set; }
        #endregion

        #region Features
        private BeastModeParametersType BeastModeParameters { get; set; }
        public SyncBedParametersType SyncBedParameters { get; set; }
        public CalibrationParametersType CalibrationParameters { get; set; }
        public BedMappingParametersType BedMappingParameters { get; set; }
        public BedMapResultsType BedMapResults { get; set; }
        public BedLevelPointsType BedLevelPoints { get; set; }

        #endregion

        #region UserProperties

        public double XYDistance { get => UserParameters.XYDistance; set => UserParameters.XYDistance = value; }

        public double ZDistance { get => UserParameters.ZDistance; set => UserParameters.ZDistance = value; }

        public double EDistance { get => UserParameters.EDistance; set => UserParameters.EDistance = value; }

        public double XYSpeed { get => UserParameters.XYSpeed; set => UserParameters.XYSpeed = value; }

        public double ZSpeed { get => UserParameters.ZSpeed; set => UserParameters.ZSpeed = value; }

        public double ESpeed { get => UserParameters.ESpeed; set => UserParameters.ESpeed = value; }

        public string FileDirectory { get; set; }

        public string FileName { get; set; }

        private int _ActiveToolHeadId = 0;

        public int ActiveToolHeadId
        {
            get { return _ActiveToolHeadId; }
            set
            {
                _ActiveToolHeadId = value;
            }
        }

        public IToolHeadHSE CurrentToolHead => _currentToolhead;
        public double TopoDisipationDistance { get => BedMappingParameters.ZTopoDisipationPosition; set => BedMappingParameters.ZTopoDisipationPosition = value; }
        #endregion

        #region Status Properties

        public AgitoStatusHandler StatusHandler { get; set; }

        public ISyncBedStatus SyncBedStatus => StatusHandler.SyncBedStatus;
        public IMiscStatus MiscStatus => StatusHandler.MiscStatus;
        public IHAL_EventHandler HAL_EventHandler { get; set; }

        public bool IsMoving
        {
            get
            {
                bool flag = false;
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

        public bool IsPrinting => Controller0.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;

        public bool IsCNCPaused => Controller0.CNCA.IsPaused;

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

        public bool IsAborted { get; private set; }
        public bool IsChecking { get; private set; }

        public bool IsSynchronized => Messenger2.GetRegister<bool>(Controller103_Registers.AXES_SYNCHRONIZE_Z);

        public bool IsABLActive { get; internal set; }

        public bool IsTouchActive => Messenger0.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsCalibrationTouchActive => Messenger0.GetRegister<bool>(Controller101_Registers.TOUCH_DONE_CAL);

        public double PrintProgress
        {
            get
            {
                if (_gcodeTotal == 0)
                {
                    return 0.0;
                }
                return _gcodeSegmentStreamer.SegmentToGcodeLine(StatusHandler.CNCStatus.InMotionId.Value) / (double)_gcodeTotal * 100.0;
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
        #endregion

        #region Alarms

        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; }
        public List<IControllerAlarm> ControllerAlarmList { get; } 

        #endregion Alarms

        public double SafeToolHeadDistance
        {
            get => Messenger0.GetRegister<double>(_safeToolHeadDistance.ToString());
            set
            {
                Messenger0.SetRegister<double>(_safeToolHeadDistance.ToString(), value);
            }
        }

        public bool EnableDynamicJogLimits
        {
            get => Messenger0.GetRegister<bool>(_enableDynamicJogLimits.ToString());
            set
            {
                Messenger0.SetRegister<bool>(_enableDynamicJogLimits.ToString(), value);
            }
        }

        #region Internal Properties

        /// <summary>
        /// Main Axes
        /// </summary>
        internal List<AgitoMainAxis> MainAxes { get; set; }

        /// <summary>
        /// Heaters
        /// </summary>
        internal List<AgitoHeater> Heaters { get; set; }

        /// <summary>
        /// Extruders
        /// </summary>
        internal List<AgitoExtruder> Extruders { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        internal AgitoMainAxis X0, Y0, Z1;
        /// <summary>
        /// Bed Axes
        /// </summary>
        internal Axis Z2, Z3;

        /// <summary>
        /// T0 Extruder
        /// </summary>
        internal AgitoExtruder E0;

        /// <summary>
        /// T0 Heater
        /// </summary>
        internal AgitoHeater H0;

        internal AgitoToolhead T0;

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        internal List<Axis> Controller0Axes { get; set; }

        /// <summary>
        /// Controller #2 contains the auxiliary Z axes and the Heater
        /// </summary>
        internal List<Axis> Controller2Axes { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        internal List<Controller> Controllers { get; set; }

        /// <summary>
        /// Agito Controller #0
        /// </summary>
        internal Controller Controller0 { get; set; }

        /// <summary>
        /// Agito Controller #2
        /// </summary>
        internal Controller Controller2 { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        internal Messenger Messenger0 { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #2
        /// </summary>
        internal Messenger Messenger2 { get; set; }

        private Register _safeToolHeadDistance;
        private Register _enableDynamicJogLimits;


        #endregion

        #region Private Properties

        private int _gcodeTotal { get; set; } = 0;

        internal AgitoToolhead _currentToolhead => _toolHeads[ActiveToolHeadId];

        #endregion

        public List<IToolHeadHSE> ToolHeads => _toolHeads.ToList<IToolHeadHSE>();

        internal List<AgitoToolhead> _toolHeads = new List<AgitoToolhead>();
        #region Peripheral properties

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


        public bool MCodeBedRequest
        {
            get => StatusHandler.MiscStatus.MCodeBedRequest.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_BED, value);
        }
        public int MCodeBedSetpoint => StatusHandler.MiscStatus.MCodeBedSetPoint.Value;

        public bool MCodeIR1Request
        {
            get => StatusHandler.MiscStatus.MCodeIR1Request.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR1, value);
        }
        public int MCodeIR1Setpoint => StatusHandler.MiscStatus.MCodeIR1SetPoint.Value;

        public bool MCodeIR2Request
        {
            get => StatusHandler.MiscStatus.MCodeIR2Request.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR2, value);
        }
        public int MCodeIR2Setpoint => StatusHandler.MiscStatus.MCodeIR2SetPoint.Value;

        public bool MCodeFFRequest
        {
            get => StatusHandler.MiscStatus.MCodeFFRequest.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_FF, value);
        }
        public int MCodeFFSetpoint => StatusHandler.MiscStatus.MCodeFFSetPoint.Value;
        public int MCodeFFPotSetpoint => StatusHandler.MiscStatus.MCodeFFPotSetPoint.Value;

        public double CalibrationMinZ
        {
            get => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.MIN_Z_CAL));
            set => Controller0.SetRegister(Controller101_Registers.MIN_Z_CAL, Z1.ConvertToCounts(value));
        }

        /// <summary>
        /// Returns which sensor was activaded
        /// </summary>
        public double CalibrationProbeSource
        {
            get => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.PROBE_SOURCE_CAL));
        }
        #endregion

        #region CNC properties

        public ON_OFF StepMode
        {
            get { return Controller0.CNCA.StepMode; }
            set { Controller0.CNCA.StepMode = value; }

        }

        public int FeedrateOverride
        {
            get { return Controller0.CNCA.SpeedPercents; }
            set { Controller0.CNCA.SpeedPercents = value; }

        }

        public double Feedrate
        {
            get
            {
                if (IsPrinting)
                {
                    double speed;

                    if (Controller0.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C)
                        speed = 0;
                    else
                        speed = X0.ConvertToUserUnits(Controller0.CNCA.DPosRef);
                    return speed;
                }
                else
                    return _currentToolhead.Speed;
            }
        }
        /// <summary>
        /// Gets/Sets the active head to the user program. 
        /// Register is only used in TCommand so far. Used for hozzle CTE
        /// </summary>
        public int activeHead_UP
        {
            get
            {
                return Controller0.GetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD);
            }
            set
            {
                Controller0.SetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD, value);
            }
        }
        public double DynamicZOffset { 
            get => _currentToolhead._z.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.USER_Z_OFFSET)); 
            set => Controller0.SetRegister<int>(Controller101_Registers.USER_Z_OFFSET, _currentToolhead._z.ConvertToCounts(value));
        }
        public TopoState TopoEnable
        {
            get
            {
                int isTopoEnabled = Controller0.GetRegister<int>(Controller101_Registers.ENABLE_TOPO);

                if (isTopoEnabled == 0)    
                {
                    return TopoState.Disabled;
                }
                else if (isTopoEnabled == 1)   
                {
                    return TopoState.Enabled;
                }
                else
                {
                    Logger.WriteLine("The error map is reading something other than disabled or 3D map.");
                    TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
                    return TopoState.Disabled;
                } 
            }
            set
            {
                if(value == TopoState.Disabled)
                {
                    Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 0);
                    Thread.Sleep(50);
                    Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
                }
                else if (value == TopoState.DisableHead)
                {
                    Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
                }
                else if (value == TopoState.Enabled)
                {
                    Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                }
                else if (value == TopoState.SetToT0)
                {
                    Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                    Thread.Sleep(50);
                    Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 0);
                }
                else if (value == TopoState.SetToT1)
                {
                    Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                    Thread.Sleep(50);
                    Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 1);
                }
            }
        }
        #endregion

        public bool IsPrintPaused
        {
            get => Messenger0.GetRegister<bool>(Controller101_Registers.PRINT_PAUSED);
            set => Messenger0.SetRegister<bool>(Controller101_Registers.PRINT_PAUSED, value);
        }

        /// <summary>
        /// If true, controller has not restarted since last set
        /// Requires manual setting in state machine
        /// </summary>
        public bool GoodStateFlag
        {
            get => Messenger0.GetRegister<bool>(Controller101_Registers.GOOD_STATE_FLAG);
            set => Messenger0.SetRegister<bool>(Controller101_Registers.GOOD_STATE_FLAG, value);
        }

        public IStatusItem<LoggerState> LoggerState => throw new System.NotImplementedException();

        public IMcodeStatus McodeStatus => throw new System.NotImplementedException();

        public IStatusItem<bool> PressureSensorStatus => throw new System.NotImplementedException();

        public IStatusItem<bool> VacuumBedStatus => throw new System.NotImplementedException();

        public IDigitalOutput[] BuildVolumeLights { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        public IStatusItem<bool>[] BuildVolumeLightsStatus => throw new System.NotImplementedException();

        public IStatusItem<bool> CalibrationSensorStatus => throw new System.NotImplementedException();
    }
}
