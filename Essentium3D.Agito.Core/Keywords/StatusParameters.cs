using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    /// <summary>
    /// Structure that contains all axis status parameters
    /// </summary>
    public class StatusParameters
    {

        #region AllStatAxisData

        /// <summary>
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary>
        public int[] CIStatus { get; internal set; } = new int[7];

        /// <summary> 
        /// ConFlt reports the error that caused the disabling of the motor. Every fault that is entered to ConFlt is also logged in ErrLog.
        /// ConFlt is cleared by the next motor enable.
        /// </summary> 
        public ConFlt ConFlt { get; internal set; }

        /// <summary> 
        /// Used to report status of homing
        /// </summary> 
        public HomingStat HomingStat { get; internal set; }

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int ComtStatus { get; internal set; }


        /// <summary> 
        /// InTargetStat indicates the progress of the motion until the target is reached.  If the position error in user units is less than InTargetTol for at least InTargetTime milliseconds then InTargetStat receives the value that indicates that the target was reached.
        /// </summary> 
        public InTargetStat InTargetStat { get; internal set; }

        /// <summary> 
        /// The LimitsStat parameter reflects the current status of the RLS (Reverse Limit Switch) and the FLS (Forward Limit Switch) inputs
        /// </summary> 
        public LimitStat LimitStat { get; internal set; }

        /// <summary> 
        /// MotionReason returns a value that represents the reason that caused the end of the latest motion. The Begin command resets MotionReason to 0.
        /// </summary> 
        public MotionReason MotionReason { get; internal set; }

        /// <summary> 
        /// MotionSamples[] is an array parameter that reports the time duration of the last (recently completed) motion.
        /// The time is reported in number of controller samples(typically for Agito’s controllers: 1/16384=61us per sample).
        /// Three times are reported, as follows:
        ///     MotionSamples[1]: The time of the motion profile itself. Independent of the actual motion of the motor/axis.
        ///     MotionSamples[2]: The time of the motion profile itself plus the time it takes for the motor to settle into the target(not including the InTargetTime).
        ///     MotionSamples[3]: The time of the motion profile itself plus the time it takes for the motor to settle into the target(including the InTargetTime).
        /// After power on or reset, all MotionSamples[] elements are set to -1, to indicate that no motion was performed yet.
        /// </summary> 
        public int[] MotionSamples { get; internal set; } = new int[3];

    /// <summary> 
    /// MotionStat reports the status of the current motion. Each bit in MotionStat represents a motion state. It is possible that more than one bit will be on in certain cases. When the motor is not in motion MotionStat = 0. 
    /// </summary> 
    public MotionStat MotionStat { get; internal set; }

        /// <summary> 
        /// MotorOn: Enable/ Disable the motor.
        /// MotorOn = 0 disables the motor.
        /// MotorOn = 1 enables the motor.
        /// </summary> 
        public ON_OFF MotorOn { get; internal set; }

        /// <summary> 
        /// MotorTemp returns the motor temperature in Celsius.
        /// </summary> 
        public int MotorTemp { get; internal set; }

        /// <summary> 
        /// PwrTemp returns the temperature in Celsius measured on the power generating part of the product. 
        /// </summary> 
        public int PwrTemp { get; internal set; }

        /// <summary> 
        /// Please refer to the ScheduleMode keyword page for detailed description of the Gain Scheduling function and its parameters.
        /// </summary> 
        public int ScheduleSet { get; internal set; }

        /// <summary> 
        /// Status bit register
        /// </summary> 
        public StatReg StatReg { get; internal set; }

        #endregion

        #region Read/Write Parameters


        /// <summary> 
        /// Used to Start Homing Process
        /// </summary> 
        public ON_OFF HomingOn => throw new NotImplementedException();

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int HomeStat => throw new NotImplementedException();

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int HWProtectBits => throw new NotImplementedException();

        /// <summary> 
        /// The IndexStat holds the current status (“0” or “1”) of the main encoder index input (for incremental encoder only).
        /// </summary> 
        public ON_OFF IndexStat => throw new NotImplementedException();

        /// <summary> 
        /// The AuxIndexStat holds the current status (“0” or “1”) of the auxiliary encoder index input (for incremental encoder only).
        /// </summary> 
        public ON_OFF AuxIndexStat => throw new NotImplementedException();

        /// <summary> 
        /// The StopOnIndex parameter defines if to stop the motion when an index (of the main encoder) is detected.
        /// </summary> 
        public ON_OFF StopOnIndex => throw new NotImplementedException();

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public ON_OFF StopOnHome => throw new NotImplementedException();

        //ProgPointer
        //ProgEventStat

        //CurrCmdIndex
        //CurrCmdControl

        /// <summary>
        /// The DCDC[] array parameter reports some measured internal supply voltages
        /// </summary>
        public int[] DCDC => throw new NotImplementedException();

        /// <summary>
        /// OperationMode determines what control loops will be activated. The values for OperationMode are:
        /// </summary>
        public OperationModeType OperationMode => throw new NotImplementedException();

        //ModeSwitchPos

        #endregion





    }
}
