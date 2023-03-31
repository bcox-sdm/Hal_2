using AAComm.Shared;
using Essentium3D.Agito.Domain;
using System;
using AAComm.Services;
using Essentium3D.Agito.Domain.Keywords;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Agito.Domain.Configuration;
using System.Security.Policy;
using System.Collections.Generic;
// using Essentium3D.Agito.Core.Features; - Alexi delete or use

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Error map compensates this axis based on other axes encoder positions. Can be 1D, 2D or 3D error compensation. 
        /// </summary>
        public Features.ErrorMapping ErrorMap { get; set; }

        /// <summary>
        /// Used to define the user units for this axis
        /// </summary>
        public UserUnits UserUnits { get; private set; } = new UserUnits { Numerator = 1, Denominator = 1 };

        /// <summary>
        /// Used to limit the user input on Jerk
        /// </summary>
        public double MaxJerk { get; set; }

        /// <summary>
        /// Tag Name used to identify this Axis on the Machine. Example CNCName = 'X'
        /// </summary>
        public string CNCName { get; set; }

        /// <summary>
        /// This parameters stores the initial configuration waiting to be dowloaded by SetParameters()
        /// </summary>
        public AxisConfiguration InitialConfiguration { get; set;}

        /// <summary>
        /// Maximum change in velocity that could be apply to the axis as a step function.
        /// Used for CNC corners
        /// </summary>
        public double JumpVelocity { get; set; }

        /// <summary>
        /// Returns true if there is no fault in the axis
        /// </summary>
        public bool NoFault => ConFlt == ConFlt.NO_FAULT;


        /// <summary>
        /// Used to masks errors
        /// </summary>
        public List<ConFlt> ConFltMaskList { get; set; } = new List<ConFlt>();

        /// <summary>
        /// Returns true if axis is already commutated
        /// </summary>
        public bool IsCommutated => ComtStatus_1 >= 100;

        /// <summary>
        /// Returns true if axis is homing
        /// </summary>
        public bool IsHomeInProgress => ((int)HomingStatus > 0) & ((int)HomingStatus < 100);

        /// <summary>
        /// Returns true if axis there was an error in homing
        /// </summary>
        public bool IsHomeError => ((int)HomingStatus < 0);

        /// <summary>
        /// Returns true if axis has been home succesfully
        /// </summary>
        public bool IsHomeSuccessful => HomingStatus == HomingStatType.HomeSuccessful;

        /// <summary>
        /// Returns true if axis is missing home
        /// </summary>
        public bool IsHomeMissing => HomingStatus == HomingStatType.NoHoming;

        /// <summary>
        /// Returns true if in Motion
        /// </summary>
        public bool IsInMotion => MotionStatus != MotionStatusType.NotInMotion;

        public bool IsInTarget => InTargetStat == InTargetStatType.TARGET_REACHED;

        public bool IsEnabled => Messenger.GetParameter<bool>("MotorOn", this.PortIdChar);


        #region Agito Keywords Keywords 
        /// <summary>
        /// Status Register
        /// </summary>
        public StatReg  StatusRegister => (StatReg)Messenger.GetParameter<int>("StatReg", this.PortIdChar);

        /// <summary>
        /// Maximum Allowed Motor Current in mA
        /// </summary>
        public int MaxMotorCurrent
        {
            get
            {
                return Messenger.GetParameter<int>("MaxMotorCurr", PortIdChar);
            }
            set
            {
                value = Math.Max(0, value);
                Messenger.SetParameter<int>("MaxMotorCurr", value, PortIdChar);
            }
        }


        /// <summary>
        /// Maximum Allowed Peak Current in mA
        /// </summary>
        public int PeakCurrent
        {
            get
            {
                return Messenger.GetParameter<int>("PeakCL", PortIdChar);
            }
            set
            {
                value = Math.Max(0, value);
                Messenger.SetParameter<int>("PeakCL", value, PortIdChar);
            }
        }


        /// <summary>
        /// Continous Current in mA
        /// </summary>
        public int ContinuousCurrent
        {
            get
            {
                return Messenger.GetParameter<int>("ContCL", PortIdChar);
            }
            set
            {
                value = Math.Max(0, value);
                Messenger.SetParameter<int>("ContCL", value, PortIdChar);
            }
        }

        /// <summary>
        /// Maximum Allowed Phase Current
        /// </summary>
        public int MaxPhaseCurrent
        {
            get
            {
                return Messenger.GetParameter<int>("MaxPhaseCurr", PortIdChar);
            }
            set
            {
                value = Math.Min(0, value);
                Messenger.SetParameter<int>("MaxPhaseCurr", value, PortIdChar);
            }
        }

        /// <summary>
        /// Hardware protect bits 
        /// </summary>
        public HWProtectBits HWProtectBits => (HWProtectBits)Messenger.GetParameter<int>("HWProtectBits", this.PortIdChar);
        /// <summary>
        /// Returns the Special Mode for this axis
        /// </summary>
        public object UserMode => Messenger.GetParameter<int>("UserMode", this.PortIdChar);

        /// <summary>
        /// Contains all position parameters collected by AllStat
        /// </summary>
        public PositionParameters PositionParams { get; internal set; } = new PositionParameters();

        /// <summary>
        /// Contains all velocity parameters collected by AllStat
        /// </summary>
        public VelocityParameters VelocityParams { get; internal set; } = new VelocityParameters();

        /// <summary>
        /// Contains all force parameters collected by AllStat
        /// </summary>
        public ForceParameters ForceParams { get; internal set; } = new ForceParameters();

        /// <summary>
        /// Contains all current parameters collected by AllStat
        /// </summary>
        public CurrentParameters CurrentParams { get; internal set; } = new CurrentParameters();

        /// <summary>
        /// Contains all voltage parameters collected by AllStat
        /// </summary>
        public VoltageParameters VoltageParams { get; internal set; } = new VoltageParameters();

        /// <summary>
        /// Contains all status parameters collected by AllStat
        /// </summary>
        public StatusParameters StatusParams { get; internal set; } = new StatusParameters();


        /// <summary>
        /// AbsTrgt is the absolute target for a point to point and for repetitive motions. AbsTrgt defines the desired target position in the end of the motion regardless of the current position.
        /// For point to point motion this will be the location in which the motion will end. For repetitive motions AbsTrgt will be one of the locations where the motor stops, and the current position will be the other location.
        /// If RelTrgt is not 0 than AbsTrgt is ignored and RelTrgt is used to determine the actual target of the next motion.
        /// AbsTrgt can be changed during motion and the target of the current motion will change immediately.
        /// </summary>
        public double AbsTrgt
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("AbsTrgt", PortIdChar));
            }
            set
            {
                Messenger.SetParameter<int>("AbsTrgt", ConvertToCounts(value), PortIdChar);
            }
        }

        /// <summary>
        /// Accel is the acceleration used for all motions in user units / sec2. 
        /// This acceleration is also used with pulse – direction command input when the indirect mode is applied.
        /// Accel can be changed during motion and the latest value will be effective immediately.
        /// If the current motion is still accelerating, the acceleration rate will be changed. 
        /// If constant velocity was reached the new acceleration value will be used the next time acceleration is required.
        /// </summary>
        public double Acceleration
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("Accel", this.PortIdChar));
            }
            set
            {
                if (value <= MaxAcceleration)
                    Messenger.SetParameter<int>("Accel", ConvertToCounts(value), this.PortIdChar);
                else
                    throw new AgitoException(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.Acceleration");
                    //OnParametersLimitsEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.Acceleration"));

            }
        }

        /// <summary> 
        /// Used to report status of homing
        /// </summary> 
        public HomingStatType HomingStat => (HomingStatType)Messenger.GetParameter<int>("HomingStat", this.PortIdChar);

        /// <summary>
        /// RelTrgt is the relative target for point to point and for repetitive motions.RelTrgt defines the desired distance of motion from the  current position. 
        /// For point to point motion this will be the location in which the motion will end.For repetitive motions RelTrgt will determine one of the locations where the motor stops, and the current position will be the other location.
        /// If RelTrgt is not 0 than AbsTrgt is ignored and RelTrgt is used to determine the actual target of the next motion.
        /// RelTrgt can be changed during motion and the target of the current motion will change immediately.
        /// </summary>
        public double RelTrgt
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("RelTrgt", PortIdChar));
            }
            set
            {
                Messenger.SetParameter<int>("RelTrgt", ConvertToCounts(value), PortIdChar);
            }
        }
        
        /// <summary>
        /// Sets the wait time in ms for repetitive commands
        /// </summary>
        public int RptWait
        {
            get
            {
                return Messenger.GetParameter<int>("RptWait", PortIdChar);
            }
            set
            {
                Messenger.SetParameter<int>("RptWait", value, PortIdChar);
            }
        }

        /// <summary>
        /// The value of Speed determines the desired speed of the motion in UsrUnits/Sec. Speed can be changed on the fly during motion. 
        /// If the current motion is in the acceleration phase or in the constant speed phase it will change to the updated speed.  
        /// </summary>
        public double Speed
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("Speed", this.PortIdChar));
            }
            set
            {
                Messenger.SetParameter("Speed", ConvertToCounts(value), this.PortIdChar);
            }
        }

        /// <summary>
        /// OperationMode determines what control loops will be activated.
        /// </summary>
        internal OperationModeType OperationMode
        {
            get
            {
                return (OperationModeType)Messenger.GetParameter<int>("OperationMode", this.PortIdChar);
            }
            set
            {
                Disable();
                Messenger.SetParameter<int>("OperationMode", (int)value, this.PortIdChar);
            }
        }

        /// <summary>
        /// OperationMode determines what control loops will be activated.
        /// </summary>
        public ComtMode CommutationMode
        {
            get
            {
                return (ComtMode)Messenger.GetParameter<int>("ComtMode[1]", this.PortIdChar);
            }
            set
            {
                Disable();
                Messenger.SetParameter<int>("ComtMode[1]", (int)value, this.PortIdChar);
            }
        }

        /// <summary>
        /// Determined the type of motion that will be performed after the next Begin command. MotionMode cannot be changed until the current motion ends.
        /// </summary>
        public MotionModeType MotionMode
        {
            get
            {
                return (MotionModeType)Messenger.GetParameter<int>("MotionMode", this.PortIdChar);
            }
            set
            {
                Messenger.SetParameter<int>("MotionMode", (int)value, this.PortIdChar);
            }
        }


        /// <summary>
        /// Determined the type of motion that will be performed after the next Begin command. MotionMode cannot be changed until the current motion ends.
        /// </summary>
        public MotorType MotorType
        {
            get
            {
                return (MotorType)Messenger.GetParameter<int>("MotorType", this.PortIdChar);
            }
            set
            {
                Messenger.SetParameter<int>("MotorType", (int)value, this.PortIdChar);
            }
        }


        /// <summary>
        /// Decel is the deceleration used for all motions in user units / sec2. 
        /// This deceleration is also used with pulse – direction command input when the indirect mode is applied.
        /// Decel can be changed during motion and the latest value will be effective immediately.If the current motion is still decelerating, the deceleration rate will be changed. Otherwise the new acceleration value will be used the next time acceleration is required.
        /// Decel is also used for deceleration after a Stop command was entered.
        /// For emergency stops EmrgDec is used.
        /// </summary>
        public double Deceleration
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("Decel", this.PortIdChar));
            }
            set
            {
                if (value <= MaxAcceleration)
                    Messenger.SetParameter<int>("Decel", ConvertToCounts(value), this.PortIdChar);
                else
                    
                    throw new AgitoException(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.Decceleration");
                    //OnParametersLimitsEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.Deceleration"));

            }
        }

        /// <summary>
        /// Returns the current position of the Axis in UserUnits
        /// </summary>
        public double Position => ConvertToUserUnits(Messenger.GetParameter<int>("Pos", this.PortIdChar));

        /// <summary>
        /// Returns the current position of the Axis in UserUnits
        /// </summary>
        public double PositionError => ConvertToUserUnits(Messenger.GetParameter<int>("PosErr", this.PortIdChar));

        /// <summary> 
        /// MotionStat reports the status of the current motion. Each bit in MotionStat represents a motion state. It is possible that more than one bit will be on in certain cases. When the motor is not in motion MotionStat = 0. 
        /// </summary>
        private MotionStatusType MotionStatus => (MotionStatusType)Messenger.GetParameter<int>("MotionStat", this.PortIdChar);

        /// <summary>
        /// InTargetStat reports if a motor is in position, defined by two other parameters, InTargetTol and IntargetTime. Also reports if motor is on/off or in motion.
        /// This should be used to determine if an axis is in position. 
        /// </summary>
        private InTargetStatType InTargetStat => (InTargetStatType)Messenger.GetParameter<int>("InTargetStat", this.PortIdChar);
        /// <summary>
        /// Used as a parameter to define InTagetStat
        /// </summary>
        private int InTargetTol 
        {
            set 
            {
                Messenger.SetParameter<int>("InTargetTol", value, this.PortIdChar);
            } 
        }
        /// <summary>
        /// Used as a parameter to define InTagetStat
        /// </summary>
        private int InTargetTime
        {
            set
            {
                Messenger.SetParameter<int>("InTargetTime", value, this.PortIdChar);
            }
        }

        /// <summary> 
        /// Used to report status of homing
        /// </summary> 
        private HomingStatType HomingStatus => (HomingStatType)Messenger.GetParameter<int>("HomingStat", this.PortIdChar);


        /// <summary> 
        /// Used to report axes errors
        /// </summary> 
        public ConFlt ConFlt => (ConFlt)Messenger.GetParameter<int>("ConFlt", this.PortIdChar);

        /// <summary>
        /// Provides Status information about the connection status of the Amplifier to the controller
        /// </summary>
        public CiStatus_1 ConnectionStatus => (CiStatus_1)Messenger.GetParameter<int>("CIStatus[1]", this.PortIdChar);

        /// <summary>
        /// Contains the Commutation status
        /// </summary>
        private int ComtStatus_1 => Messenger.GetParameter<int>("ComtStatus[1]", this.PortIdChar);

        /// <summary>
        /// Returns the current velocity of the Axis in UserUnits
        /// </summary>
        public double Velocity
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("Vel[1]", this.PortIdChar));
            }
        }

        /// <summary>
        /// Return 1 if is possible to do MotorOn, for errors that could be catched on Motor Off
        /// If MotorOn =1 it returns 1
        /// </summary>
        public bool CanMotorOn
        {
            get
            {
                int response = Messenger.GetParameter<int>("CanMotorOn", this.PortIdChar);
                return response == 1 ? true : false;
            }
        }


        /// <summary>
        /// Returns the error code during MotorOff
        /// </summary>
        public AgitoErrors CanMotorOnFault
        {
            get
            {
                int response = Messenger.GetParameter<int>("CanMotorOn", this.PortIdChar);
                return response == 1 ?  AgitoErrors.NO_ERROR : (AgitoErrors)response;
            }
        }

        /// <summary>
        /// EmergDec is the emergency deceleration in UsrUnits/Sec2. This parameter should normally be set to a much higher deceleration than decal. 
        /// The value in EmrgDec is used when the motion has to be stopped by one of the following reasons:
        /// Hardware limit
        /// Software limit
        /// </summary>
        public double EmergencyDeceleration
        {
            get
            {
                return ConvertToUserUnits(Messenger.GetParameter<int>("EmrgDec", this.PortIdChar));
            }
            set
            {
                if (value <= MaxAcceleration)
                    Messenger.SetParameter<int>("EmrgDec", ConvertToCounts(value), this.PortIdChar);
                else
                    throw new AgitoException(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.EmergencyDeceleration = {value} > {MaxAcceleration}");
                    //OnParametersLimitsEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.OUT_LIMITS, $"{this.PortIdChar}.EmergencyDeceleration"));
            }
        }

        /// <summary>
        /// Value used to limit the accepted values for Acceleration property.
        /// </summary>
        public double MaxAcceleration
        {
            get
            {
                return Math.Round(ConvertToUserUnits(Messenger.GetParameter<int>("MaxAcc", this.PortIdChar)));
            }
            set
            {
                Messenger.SetParameter<int>("MaxAcc", ConvertToCounts(value), this.PortIdChar);
            }
        }
        
        /// <summary>
        /// Jerk defines the time it takes to build the desired acceleration (or deceleration) in all profiler-based motions.
        /// </summary>
        public JerkType Jerk
        {
            get
            {
                return (JerkType)Messenger.GetParameter<int>("Jerk", this.PortIdChar);
            }
            set
            {
                Messenger.SetParameter<int>("Jerk", (int)value, this.PortIdChar);
            }
        }

        public double MotorCurrent => Messenger.GetParameter<int>("MotorCurr", PortIdChar) * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER;

        public MotionReasonType MotionReason => (MotionReasonType) (Messenger.GetParameter<int>("MotionReason", PortIdChar));

        public bool IsCommutating =>  ComtStatus_1 == 1;

        /// <summary>
        /// Maximum allowed position for the axis
        /// </summary>
        public double MaxPositionLimit
        {
            get
            {
                return Math.Round(ConvertToUserUnits(Messenger.GetParameter<int>("FwdPLim", this.PortIdChar)));
            }
            set
            {
                Messenger.SetParameter<int>("FwdPLim", ConvertToCounts(value), this.PortIdChar);
            }
        }
        
        /// <summary>
        /// Minimum allowed position for the axis
        /// </summary>
        public double MinPositionLimit
        {
            get
            {
                return Math.Round(ConvertToUserUnits(Messenger.GetParameter<int>("RevPLim", this.PortIdChar)));
            }
            set
            {
                Messenger.SetParameter<int>("RevPLim", ConvertToCounts(value), this.PortIdChar);
            }
        }
        #endregion

    }
}
