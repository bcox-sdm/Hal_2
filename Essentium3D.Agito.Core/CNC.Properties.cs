using AAComm.Services;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Keywords;
using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Contains all FIFO parameters and Methods as defined by Agito Documentation
    /// </summary>
    public partial class CNC
    {
        #region Members

        internal int[] _status = new int[12];
        private Messenger _messenger;

        #endregion Members

        #region Properties

        #region Parameters

        /// <summary>
        /// Contains all the properties but loaded from Allstat, use this for HMI applications
        /// </summary>
        public CNCParameters Parameters { get; internal set; } = new CNCParameters();

        /// <summary>
        /// Contains the list of axis that will get involved in CNC motion
        /// </summary>
        public List<Axis> InvolvedAxes;

        /// <summary>
        /// To support multiple CNC. Example CNCA, CNCB
        /// </summary>
        public char Id { get; }

        /// <summary>
        /// Indicates if CNC motion is Paused.
        /// </summary>
        //public bool IsPaused { get; internal set; } = false;
        public bool IsPaused => _messenger.GetParameter<bool>($"CNC{this.Id}Pause");

        /// <summary>
        /// Status[1] Index to CNC$FIFO[] (CNC FIFO memory buffer) to the entry of the oldest element in the CNC FIFO. 
        /// Note: it is also the location of the start of the oldest segment in the CNC FIFO.
        /// </summary>
        public int OldesEntry => _messenger.GetParameter<int>($"CNC{this.Id}Status[1]");

        /// <summary>
        /// Status[2] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the last pushed item.
        /// </summary>
        public int LastPushedEntry => _messenger.GetParameter<int>($"CNC{this.Id}Status[2]");

        /// <summary>
        /// Status[3] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the start of the last pushed (or being pushed) segment.
        /// </summary>
        public int LastSegmentEntry => _messenger.GetParameter<int>($"CNC{this.Id}Status[3]");

        /// <summary>
        /// Status[4] Total number of parameters that need to be pushed for the currently being pushed segment.
        /// Function of the segment type. 0 if there is no open segment that is being pushed now.
        /// </summary>
        public int LastSegmentTotalNumParameters => _messenger.GetParameter<int>($"CNC{this.Id}Status[4]");

        /// <summary>
        /// Status[5] Number of parameters that still need to be pushed for the currently being pushed segment. 
        /// 0 if there is no open segment that is being pushed now.
        /// </summary>
        public int LastSegmentNeedToPushNumParameters => _messenger.GetParameter<int>($"CNC{this.Id}Status[5]");

        /// <summary>
        /// Status[6] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the start of the currently executed segment (valid during CNC FIFO motion).
        /// </summary>
        public int InMotionSegmentEntry => _messenger.GetParameter<int>($"CNC{this.Id}Status[6]");

        /// <summary>
        /// Status[7] Free space within the CNC FIFO A (number of unused 32 bits entries).
        /// Note that the controller avoids placing new segments at the last 20 entries of the CNC FIFO(helps for more efficient handling of the cyclic CNC FIFO handling). 
        /// As a result, the user should not try to push segments if the free space is reaching a value close to 20.
        /// </summary>
        public int FreeSpace => _messenger.GetParameter<int>($"CNC{this.Id}Status[7]");

        /// <summary>
        /// Status[8] The last ID that was used (or is currently used if a segment was pushed and not yet closed).
        /// </summary>
        public int LastUsedId => _messenger.GetParameter<int>($"CNC{this.Id}Status[8]");

        /// <summary>
        /// Status[9] During motion, the ID of the currently executed segment.
        /// </summary>
        public int InMotionId => _messenger.GetParameter<int>($"CNC{this.Id}Status[9]");

        /// <summary>
        /// Status[10] Status of CNC
        /// </summary>
        public CNCFIFOMotionStatus CNC_FIFO_MotionStatus => (CNCFIFOMotionStatus)_messenger.GetParameter<int>($"CNC{this.Id}Status[10]");

        /// <summary>
        /// Status[11] Holds (bit per axis) the axes that are participating in the active CNC motion (member axes),
        /// as defined when the motion was started (not specifically for the current motion segment which can involve a subgroup of the participating axes).
        /// </summary>
        public CNCMemberAxes CNC_Status_CNC_FIFO_MemberAxes => (CNCMemberAxes)_messenger.GetParameter<int>($"CNC{this.Id}Status[11]");

        /// <summary>
        /// Status[12] Holds (bit per axis) the axes that are participating in the currently active motion segment (always a subgroup of the CNC member axes).
        /// </summary>
        public CNCMemberAxes CNC_FIFO_Involved_Axes => (CNCMemberAxes)_messenger.GetParameter<int>($"CNC{this.Id}Status[12]");

        /// <summary>
        /// Current desired position along the CNC 
        /// </summary>
        public int PosRef => _messenger.GetParameter<int>($"CNC{this.Id}PosRef");

        /// <summary>
        /// Derivative of PosRef, meaning the current vector velocity of the profiler.
        /// </summary>
        public int DPosRef => _messenger.GetParameter<int>($"CNC{this.Id}DPosRef");

        #endregion Parameters

        #region Read Only

        /// <summary>
        /// Represent the desired vector acceleration along the CNC path, for the currently active segment.
        /// Affected by Speed Factor (Percentage)
        /// </summary>
        public int Accel => _messenger.GetParameter<int>($"CNC{this.Id}Accel", InvolvedAxes[0].PortIdChar);

        /// <summary>
        /// Represent the desired vector speed along the CNC path, for the currently active segment. 
        /// Affected by Speed Factor (Percentage)
        /// </summary>
        public int Speed => _messenger.GetParameter<int>($"CNC{this.Id}Speed", InvolvedAxes[0].PortIdChar);

        /// <summary>
        /// Represent the desired vector deceleration along the CNC path, for the currently active segment.
        /// Affected by Speed Factor (Percentage)
        /// </summary>
        public int Decel => _messenger.GetParameter<int>($"CNC{this.Id}Decel", InvolvedAxes[0].PortIdChar);

        /// <summary>
        /// NOT SUPPORTED YET. Represent the desired vector Jerk along the CNC path, for the currently active segment.
        /// Affected by Speed Factor (Percentage)
        /// </summary>
        public int Jerk => _messenger.GetParameter<int>($"CNC{this.Id}Jerk", InvolvedAxes[0].PortIdChar);

        /// <summary>
        /// Represent the desired end vector speed along the CNC path, for the currently active segment.
        /// Affected by Speed Factor (Percentage)
        /// </summary>
        public int EndSpeed => _messenger.GetParameter<int>($"CNC{this.Id}EndSpeed", InvolvedAxes[0].PortIdChar);

        /// <summary>
        /// Distance to move, at the currently active segment, along the CNC path.
        /// </summary>
        public int AbsTrgt => _messenger.GetParameter<int>($"CNC{this.Id}AbsTrgt", InvolvedAxes[0].PortIdChar);

        #endregion Read Only

        #region Write/Read

        /// <summary>
        /// The CNC vector deceleration to use in case of emergency stop (hitting hardware Reverse/Forward Limit Switches, or reaching software RevPLim/FwdPLim position limits).
        /// </summary>
        public int EmrgDec
        {
            get
            {
                return _messenger.GetParameter<int>($"CNC{this.Id}EmrgDec", InvolvedAxes[0].PortIdChar);
            }
            set
            {
                _messenger.SetParameter<int>($"CNC{this.Id}EmrgDec", value, InvolvedAxes[0].PortIdChar);
            }
        }

        /// <summary>
        /// Feedrate override: Used by the user to scale the ONLY the CNC speed along the CNC path. By affecting the speed this parameter also affects the duration of time that will be needed to perform the total CNC motion.
        /// A value of 100 (%) means that the motion will be according to the values defined in the CNC FIFO segments.A value of 50 (%), for example, means that the CNC will be performed at twice the time that was needed to perform the nominal CNC motion as defined in the CNC FIFO.
        /// </summary>
        public int SpeedPercents
        {
            get => _messenger.GetParameter<int>($"CNC{this.Id}SpeedPer", InvolvedAxes[0].PortIdChar);
            set => _messenger.SetParameter<int>($"CNC{this.Id}SpeedPer", value, InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// Speed and Accelleration multiplier in units of percentage. This parameter scales all speed and accel/decel values by the specified percentage. 
        /// Note that while similar to <see cref="SpeedPercents"/>, the corresponding CNC completion time calculation should consider that the accelerations are affected by this value.
        /// </summary>
        public int Percents
        {
            get => _messenger.GetParameter<int>($"CNC{this.Id}Percents", InvolvedAxes[0].PortIdChar);
            set => _messenger.SetParameter<int>($"CNC{this.Id}Percents", value, InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// The value of CNCAStepMode can be written at any time, even during motion.
        /// When 0, the CNC motion will act normally(no step mode).
        /// When 1, the CNC engine will halt at the end of each segment and will wait for CNCADoStep = 1 (see below) to perform the next segment(and halt again at the end of that segment).
        /// The End Speed of each segment is forced to 0, even if a different value is defined as part of the segment definition.
        /// Any user command to stop the motion(StopCNCA, Stop, Abort) will force CNCAStepMode parameter to 0.
        /// </summary>
        public ON_OFF StepMode
        {
            get
            {
                return (ON_OFF)_messenger.GetParameter<int>($"CNC{this.Id}StepMode");
            }
            set
            {
                _messenger.SetParameter<int>($"CNC{this.Id}StepMode", (int)value);
            }
        }

        #endregion  Write/Read

        #endregion Properties

        #region Constructor

        #endregion Constructor

        #region Methods

        #endregion Methods
    }
}
