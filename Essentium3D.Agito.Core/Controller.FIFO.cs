using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public partial class Controller
    {
        /// <summary>
        /// Contains all FIFO parameters and Methods as defined by Agito Documentation
        /// </summary>
        public class FIFO
        {
            #region Parameters
            /// <summary>
            /// Contains Index, FreeEntries, CountDown, SegmentVelocity, SegmentAcceleration
            /// </summary>
            internal int[] Status = new int[5];

            /// <summary>
            /// Defines the period of time, in [samples], for a motion segment.
            /// </summary>
            public int CycleTime { get; internal set; }

            /// <summary>
            /// This keyword shows the FIFO as an array. It shows the “type” entries. Each element in the array is a part of a FIFO entry. The complete FIFO entry consists of a value (see previous item) and of the type of this value.
            /// </summary>
            public int[] Type { get; internal set; }

            /// <summary>
            /// This keyword shows the FIFO as an array. It shows the “value” entries. Each element in the array is a part of a FIFO entry. The complete FIFO entry consists of this value and of the type of this value (see next item).
            /// </summary>
            public int[] Value { get; internal set; }

            /// <summary>
            /// FIFOStatus[1] Holds the current value of the pointer into the FIFO.
            /// </summary>
            public int Index => Status[0];

            /// <summary>
            /// FIFOStatus[2] Holds the number of free entries in the FIFO.
            /// </summary>
            public int FreeEntries => Status[1];

            /// <summary>
            /// FIFOStatus[3] Holds the number of [samples] remained to complete the current motion segment.
            /// </summary>
            public int CountDown => Status[2];

            /// <summary>
            /// FIFOStatus[4] Holds the velocity that is used in this segment, in [counts/sec].
            /// </summary>
            public int SegmentVelocity => Status[3];

            /// <summary>
            /// FIFOStatus[5] Holds the acceleration that is used in this segment, in [counts/sec2].
            /// </summary>
            public int SegmentAcceleration => Status[4];
            #endregion

            #region Methods

            //Missing to implement
            /*
            /// <summary>
            /// Push a value into the FIFO that will be used as a new value for FIFOCycleTime.
            /// </summary>
            public void PushCycle()
            { throw new NotImplementedException(); }

            /// <summary>
            /// Push a value into the FIFO that will be used as a motion segment instruction. 
            /// The motion segment is of type Velocity (linear position) and the value defines the delta position (in [counts] and scaled by the control sampling frequency) for this segment (from its start till its end).
            /// </summary>
            public void PushLinP()
            { throw new NotImplementedException(); }

            /// <summary>
            /// Push a value into the FIFO that will be used as a motion segment instruction. The motion segment is of type Velocity (linear position) and the value defines the velocity (in [counts/sec]) during this segment.
            /// </summary>
            public void PushLinV()
            { throw new NotImplementedException(); }

            /// <summary>
            /// Push a value into the FIFO that will be used as a motion segment instruction. 
            /// The motion segment is of type Acceleration (parabolic position) and the value defines the delta position (in [counts] and scaled by the control sampling frequency) for this segment (from its start till its end).
            /// </summary>
            public void PushParamP()
            { throw new NotImplementedException(); }

            /// <summary>
            /// Push a value into the FIFO that will be used as a motion segment instruction. The motion segment is of type Acceleration (parabolic position) and the value defines the acceleration (in [counts/sec2]) during this segment.
            /// </summary>
            public void PushParamA()
            { throw new NotImplementedException(); }

            /// <summary>
            /// 
            /// </summary>
            public void Remove()
            { throw new NotImplementedException(); }

            /// <summary>
            /// 
            /// </summary>
            public void Clear()
            { throw new NotImplementedException(); }

            /// <summary>
            /// 
            /// </summary>
            public void StopFIFO()
            { throw new NotImplementedException(); }

            */

            #endregion
        }


    }
}
