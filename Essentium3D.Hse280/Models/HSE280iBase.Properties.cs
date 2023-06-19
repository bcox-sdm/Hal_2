using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Support.Interfaces;

using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse280.Settings;


namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Base single head implementation. 
    /// </summary>
    public abstract partial class HSE280iBase
    {
        #region IMPORTED FROM HSE_BASE

        #region FOR PRODUCTS WITH SYNC BED 

        public SyncBedSettings SyncBedParameters { get; set; }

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

        #region HSE 280 Peripherals

        /// <summary>
        /// Calibration Sensor
        /// </summary>
        public IDigitalInput CalibrationSensor { get; internal set; }

        /// <summary>
        /// Controls the Build Volume Lights 
        /// </summary>
        public IDigitalOutput[] BuildVolumeLights { get; set; } = new IDigitalOutput[2];

        /// <summary>
        /// Controls the Vacuum Bed Pump 
        /// </summary>
        public IDigitalOutput VacuumBed { get; set; }

        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        public IDigitalInput PressureAlarm { get; protected set; }

        #endregion HSE 280 Peripherals

        #region Feature Parameters

        public CalibrationSettings CalibrationParameters { get; set; }
        public BeastModeSettings BeastModeSettings { get; set; }

        public BedLevelPointSettings BedLevelPoints { get; set; }

        #endregion


        #endregion IMPORTED FROM HSE_BASE

        public bool IsSynchronized => Messenger103.GetRegister<bool>(registers.Controller103.AXES_SYNCHRONIZE_Z);

        public bool up101Done { get; internal set; }

        public bool up103Done { get; internal set; }

        public override double TopoDisipationDistance { get => BedMapSettings.ZTopoDisipationPosition; set => BedMapSettings.ZTopoDisipationPosition = value; }

        public override bool IsHoming
        {
            get
            {
                bool isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);
                SynchronizedAxes.ForEach(a => isHoming |= a.IsHomeInProgress);
                return isHoming;
            }
        }

        public override bool IsHomeSuccessful
        {
            get
            {
                bool isHomeSuccessful = true;
                _toolHeads.ForEach(t => isHomeSuccessful &= t.IsHomeSuccessful);
                SynchronizedAxes.ForEach(a => isHomeSuccessful &= a.IsHomeSuccessful);
                return isHomeSuccessful;
            }
        }

        public bool IsABLActive { get; protected set; }

        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(registers.Controller101.TOUCH_DONE_CAL);

        public override double PrintProgress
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

        public override long PrintTotalLines
        {
            get
            {
                return _gcodeTotal;
            }
        }

        public override long PrintCurrentLine
        {
            get
            {
               
                return _gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value);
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

        public override bool IsPrintPaused
        {
            get => Messenger101.GetRegister<bool>(registers.Controller101.PRINT_PAUSED);
            set => Messenger101.SetRegister<bool>(registers.Controller101.PRINT_PAUSED, value);
        }

        /// <summary>
        /// If true, controller has not restarted since last set
        /// Requires manual setting in state machine
        /// </summary>
        public bool GoodStateFlag
        {
            get => Messenger101.GetRegister<bool>(registers.Controller101.GOOD_STATE_FLAG);
            set => Messenger101.SetRegister<bool>(registers.Controller101.GOOD_STATE_FLAG, value);
        }

        public override ON_OFF StepMode
        {
            get { return Controller101.CNCA.StepMode; }
            set { Controller101.CNCA.StepMode = value; }

        }

        public override int FeedrateOverride
        {
            get { return Controller101.CNCA.SpeedPercents; }
            set { Controller101.CNCA.SpeedPercents = value; }

        }


        /// <summary>
        /// Gets/Sets the active head to the user program. 
        /// Register is only used in TCommand so far. Used for hozzle CTE
        /// </summary>
        public int ActiveHeadUp
        {
            get => Controller101.GetRegister<int>(registers.Controller101.ACTIVE_TOOL_HEAD);
            set => Controller101.SetRegister<int>(registers.Controller101.ACTIVE_TOOL_HEAD, value);
        }

        public override double DynamicZOffset
        {
            get => _currentToolhead.Z.ConvertToUserUnits(Controller101.GetRegister<int>(registers.Controller101.USER_Z_OFFSET));
            set => Controller101.SetRegister<int>(registers.Controller101.USER_Z_OFFSET, _currentToolhead.Z.ConvertToCounts(value));
        }

        public override TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }

        public double CalibrationMinZ
        {
            get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(registers.Controller101.MIN_Z_CAL));
            set => Controller101.SetRegister(registers.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value));
        }

        /// <summary>
        /// Returns which sensor was activaded
        /// </summary>
        public double CalibrationProbeSource => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(registers.Controller101.PROBE_SOURCE_CAL));




    }
}
