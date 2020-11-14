using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    public class CNCParameters
    {
        public int Status_1 {get; internal set;}
        public int Status_2 {get; internal set;}
        public int Status_3 {get; internal set;}
        public int Status_4 {get; internal set;}
        public int Status_5 {get; internal set;}
        public int Status_6 {get; internal set;}
        public int Status_7 {get; internal set;}
        public int Status_8 {get; internal set;}
        public int Status_9 { get; internal set; }
        public int Status_10 { get; internal set; }
        public int Status_11 { get; internal set; }
        public int Status_12 { get; internal set; }

        public  int DPosRef { get; internal set; }
        public int PosRef { get; internal set; }


        /// <summary>
        /// Status[1] Index to CNC$FIFO[] (CNC FIFO memory buffer) to the entry of the oldest element in the CNC FIFO. 
        /// Note: it is also the location of the start of the oldest segment in the CNC FIFO.
        /// </summary>
        public int OldesEntry => _status_1;

        /// <summary>
        /// Status[2] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the last pushed item.
        /// </summary>
        public int LastPushedEntry => _status_2;

        /// <summary>
        /// Status[3] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the start of the last pushed (or being pushed) segment.
        /// </summary>
        public int LastSegmentEntry => _status_3;

        /// <summary>
        /// Status[4] Total number of parameters that need to be pushed for the currently being pushed segment.
        /// Function of the segment type. 0 if there is no open segment that is being pushed now.
        /// </summary>
        public int LastSegmentTotalNumParameters => _status_4;

        /// <summary>
        /// Status[5] Number of parameters that still need to be pushed for the currently being pushed segment. 
        /// 0 if there is no open segment that is being pushed now.
        /// </summary>
        public int LastSegmentNeedToPushNumParameters => _status_5;

        /// <summary>
        /// Status[6] Index to CNCAFIFO[] (CNC FIFO memory buffer) to the entry of the start of the currently executed segment (valid during CNC FIFO motion).
        /// </summary>
        public int InMotionSegmentEntry => _status_6;

        /// <summary>
        /// Status[7] Free space within the CNC FIFO A (number of unused 32 bits entries).
        /// Note that the controller avoids placing new segments at the last 20 entries of the CNC FIFO(helps for more efficient handling of the cyclic CNC FIFO handling). 
        /// As a result, the user should not try to push segments if the free space is reaching a value close to 20.
        /// </summary>
        public int FreeSpace => _status_7;


        /// <summary>
        /// Status[8] The last ID that was used (or is currently used if a segment was pushed and not yet closed).
        /// </summary>
        public int LastUsedId => _status_8;

        /// <summary>
        /// Status[9] During motion, the ID of the currently executed segment.
        /// </summary>
        public int InMotionId => _status_9;

        /// <summary>
        /// Status[10] Status of CNC
        /// </summary>
        public CNCFIFOMotionStatus CNC_FIFO_MotionStatus => (CNCFIFOMotionStatus)_status_10;

        /// <summary>
        /// Status[11] Holds (bit per axis) the axes that are participating in the active CNC motion (member axes),
        /// as defined when the motion was started (not specifically for the current motion segment which can involve a subgroup of the participating axes).
        /// </summary>
        public CNCMemberAxes CNC_Status_CNC_FIFO_MemberAxes => (CNCMemberAxes)_status_11;

        /// <summary>
        /// Status[12] Holds (bit per axis) the axes that are participating in the currently active motion segment (always a subgroup of the CNC member axes).
        /// </summary>
        public CNCMemberAxes CNC_FIFO_Involved_Axes => (CNCMemberAxes)_status_12;

    }
}
