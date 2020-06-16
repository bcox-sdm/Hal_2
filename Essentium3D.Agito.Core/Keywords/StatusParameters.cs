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
    public struct StatusParameters
    {
        /// <summary> 
        /// MotorOn: Enable/ Disable the motor.
        /// MotorOn = 0 disables the motor.
        /// MotorOn = 1 enables the motor.
        /// </summary> 
        public ON_OFF MotorOn;

        /// <summary> 
        /// MotionStat reports the status of the current motion. Each bit in MotionStat represents a motion state. It is possible that more than one bit will be on in certain cases. When the motor is not in motion MotionStat = 0. 
        /// </summary> 
        public MotionStat MotionStat;

        /// <summary> 
        /// MotionReason returns a value that represents the reason that caused the end of the latest motion. The Begin command resets MotionReason to 0.
        /// </summary> 
        public MotionReason MotionReason;

        /// <summary> 
        /// InTargetStat indicates the progress of the motion until the target is reached.  If the position error in user units is less than InTargetTol for at least InTargetTime milliseconds then InTargetStat receives the value that indicates that the target was reached.
        /// </summary> 
        public InTargetStat InTargetStat;
        /// <summary> 
        /// MotionSamples[] is an array parameter that reports the time duration of the last (recently completed) motion.
        /// The time is reported in number of controller samples(typically for Agito’s controllers: 1/16384=61us per sample).
        /// Three times are reported, as follows:
        ///     MotionSamples[1]: The time of the motion profile itself. Independent of the actual motion of the motor/axis.
        ///     MotionSamples[2]: The time of the motion profile itself plus the time it takes for the motor to settle into the target(not including the InTargetTime).
        ///     MotionSamples[3]: The time of the motion profile itself plus the time it takes for the motor to settle into the target(including the InTargetTime).
        /// After power on or reset, all MotionSamples[] elements are set to -1, to indicate that no motion was performed yet.
        /// </summary> 
        public int[] MotionSamples;

        /// <summary> 
        /// Status bit register
        /// </summary> 
        public StatReg StatReg;

        /// <summary> 
        /// ConFlt reports the error that caused the disabling of the motor. Every fault that is entered to ConFlt is also logged in ErrLog.
        /// ConFlt is cleared by the next motor enable.
        /// </summary> 
        public ConFlt ConFlt;

        /// <summary> 
        /// Please refer to the ScheduleMode keyword page for detailed description of the Gain Scheduling function and its parameters.
        /// </summary> 
        public int ScheduleSet;

        /// <summary> 
        /// Used to report status of homing
        /// </summary> 
        public HomingStat HomingStat;

        /// <summary> 
        /// Used to Start Homing Process
        /// </summary> 
        public ON_OFF HomingOn;

        /// <summary> 
        /// The LimitsStat parameter reflects the current status of the RLS (Reverse Limit Switch) and the FLS (Forward Limit Switch) inputs
        /// </summary> 
        public LimitsStat LimitStat;

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int HomeStat;

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int ComtStatus;

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public int HWProtectBits;

        /// <summary> 
        /// The IndexStat holds the current status (“0” or “1”) of the main encoder index input (for incremental encoder only).
        /// </summary> 
        public ON_OFF IndexStat;

        /// <summary> 
        /// The AuxIndexStat holds the current status (“0” or “1”) of the auxiliary encoder index input (for incremental encoder only).
        /// </summary> 
        public ON_OFF AuxIndexStat;

        /// <summary> 
        /// The StopOnIndex parameter defines if to stop the motion when an index (of the main encoder) is detected.
        /// </summary> 
        public ON_OFF StopOnIndex;

        /// <summary> 
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary> 
        public ON_OFF StopOnHome;

        //ProgPointer
        //ProgEventStat

        /// <summary> 
        /// PwrTemp returns the temperature in Celsius measured on the power generating part of the product. 
        /// </summary> 
        public int PwrTemp;

        /// <summary> 
        /// MotorTemp returns the motor temperature in Celsius.
        /// </summary> 
        public int MotorTemp;


        //CurrCmdIndex
        //CurrCmdControl


        /// <summary>
        /// The DCDC[] array parameter reports some measured internal supply voltages
        /// </summary>
        public int[] DCDC;

        /// <summary>
        /// OperationMode determines what control loops will be activated. The values for OperationMode are:
        /// </summary>
        public OperationModeType OperationMode;

        //ModeSwitchPos

        /// <summary>
        /// Documentation is not available yet for this keyword. Please contact Agito-Akribis for support..
        /// </summary>
        public int CIStatus;

    }
}
