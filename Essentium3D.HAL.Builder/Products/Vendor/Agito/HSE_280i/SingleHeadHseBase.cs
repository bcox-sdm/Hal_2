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

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract class SingleHeadHseBase : HseBase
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
        
        public bool IsSynchronized => Messenger2.GetRegister<bool>(Controller102_Registers.AXES_SYNCHRONIZE_Z);
        
        public bool up101Done { get; internal set; }
        
        public bool up103Done { get; internal set; }
        
        public string FileDirectory { get; set; }
        
        public string FileName { get; set; }
        
        public IToolHeadHSE CurrentToolHead => _currentToolhead;
        
        public double TopoDisipationDistance { get => BedFindParameters.ZTopoDisipationPos; set => BedFindParameters.ZTopoDisipationPos = value; }
                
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
        
        public bool IsAborted { get; protected set; }
        
        public bool IsChecking { get; protected set; }
        
        public bool IsABLActive { get; protected set; }
        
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

        public double Feedrate => GetFeedRate();

        /// <summary>
        /// Gets/Sets the active head to the user program. 
        /// Register is only used in TCommand so far. Used for hozzle CTE
        /// </summary>
        public int ActiveHeadUp
        {
            get => Controller0.GetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD);
            set => Controller0.SetRegister<int>(Controller101_Registers.ACTIVE_TOOL_HEAD, value);
        }

        public double DynamicZOffset
        {
            get => _currentToolhead._z.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.USER_Z_OFFSET));
            set => Controller0.SetRegister<int>(Controller101_Registers.USER_Z_OFFSET, _currentToolhead._z.ConvertToCounts(value));
        }

        public TopoState TopoEnable
        {
            get => GetTopoState();
            set => SetTopoState(value);
        }

        public bool MCodeBedRequest
        {
            get => MiscStatus.MCodeBedRequest.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_BED, value);
        }

        public int MCodeBedSetpoint => MiscStatus.MCodeBedSetPoint.Value;

        public bool MCodeIR1Request
        {
            get => MiscStatus.MCodeIR1Request.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR1, value);
        }

        public int MCodeIR1Setpoint => MiscStatus.MCodeIR1SetPoint.Value;

        public bool MCodeIR2Request
        {
            get => MiscStatus.MCodeIR2Request.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_IR2, value);
        }

        public int MCodeIR2Setpoint => MiscStatus.MCodeIR2SetPoint.Value;

        public bool MCodeFFRequest
        {
            get => MiscStatus.MCodeFFRequest.Value;
            set => Controller0.SetRegister<bool>(Controller101_Registers.MCODE_REQUEST_FF, value);
        }

        public int MCodeFFSetpoint => MiscStatus.MCodeFFSetPoint.Value;

        public int MCodeFFPotSetpoint => MiscStatus.MCodeFFPotSetPoint.Value;

        public double CalibrationMinZ
        {
            get => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.MIN_Z_CAL));
            set => Controller0.SetRegister(Controller101_Registers.MIN_Z_CAL, Z1.ConvertToCounts(value));
        }

        /// <summary>
        /// Returns which sensor was activaded
        /// </summary>
        public double CalibrationProbeSource => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.PROBE_SOURCE_CAL));

        public List<IToolHeadHSE> ToolHeads => _toolHeads.ToList<IToolHeadHSE>();

        #endregion Properties

        #region Constructor

        public SingleHeadHseBase()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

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

        /// <summary>
        /// Commands the offsets to the Synchronized Z Axis
        /// </summary>
        /// <param name="z2Offset"> In User Units (mm) </param>
        /// <param name="z3Offset"> In User Units (mm) </param>
        public void SyncAxes_SetOffsets(double z2Offset, double z3Offset)
        {
            //TODO: Replace for configuration files
            Controller2.SetRegister<int>(Controller102_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(z2Offset));
            Controller2.SetRegister<int>(Controller102_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(z3Offset));
            Logger.WriteLine($"Applying Sync Axes Offsets...");
            while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir))
            {
                Thread.Sleep(500);
            }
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

        public void AbortCalibrationRoutine()
        {
            _mreCalibration.Reset();

            // Reset position limits if aborted.
            SetDefaultLimits();

            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_T0, false);
            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_T1, false);
            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_CAL, false);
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
            Z1.SetPositionLimits(MachineParameters.ZMinLimit + zLimitOffset, MachineParameters.ZMaxLimit);
            Z1.Enable();
        }

        /// <summary>
        /// Reloads the MachineParameters settings from JSON file
        /// </summary>
        public void ReloadMachineParameters()
        {
            MachineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.MACHINE_PARAMS}"));
        }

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
            _statusHandler.Stop();
            HAL_EventHandler.Stop();

            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.Disconnect();
            }
        }

        public void Halt()
        {
            MainAxes.ForEach(a => a.Stop());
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
            int isTopoEnabled = Controller0.GetRegister<int>(Controller101_Registers.ENABLE_TOPO);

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
                Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 0);
                Thread.Sleep(50);
                Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 0);
            }
            else if (state == TopoState.SetToT1)
            {
                Controller0.SetRegister<int>(Controller101_Registers.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller0.SetRegister<int>(Controller101_Registers.ERRMAP_TOOLHEAD, 1);
            }
        }

        private double GetFeedRate()
        {
            if (IsPrinting)
            {
                return Controller0.CNCA.CNC_FIFO_Involved_Axes == CNCMemberAxes.C ? 0 : X0.ConvertToUserUnits(Controller0.CNCA.DPosRef);
            }

            return _currentToolhead.Speed;
        }

        #endregion Private

        #endregion Methods
    }
}
