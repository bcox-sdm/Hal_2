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
    public abstract partial class HSE280iBase : HseBase
    {

        #region IMPORTED FROM HSE_BASE


        #region FOR PRODUCTS WITH SYNC BED 

        public SyncBedParametersType SyncBedParameters { get; set; }
        /// <summary>
        /// BedStatus
        /// </summary>
        public ISyncBedStatus SyncBedStatus { get; private set; }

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

        public bool IsSynchronized => Messenger103.GetRegister<bool>(Controller103_Registers.AXES_SYNCHRONIZE_Z);

        public bool up101Done { get; internal set; }

        public bool up103Done { get; internal set; }

        public string FileDirectory { get; set; }

        public string FileName { get; set; }


        public double TopoDisipationDistance { get => BedMappingParameters.ZTopoDisipationPosition; set => BedMappingParameters.ZTopoDisipationPosition = value; }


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
                SynchronizedAxes.ForEach(a => isHomeSuccessful &= a.IsHomeSuccesful);
                return isHomeSuccessful;
            }
        }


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

        


    }
}
