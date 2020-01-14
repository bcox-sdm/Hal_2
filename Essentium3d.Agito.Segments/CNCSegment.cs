//#define SUPPORT_GNODE
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments
{
    public class CNCSegment
    {
        #region Fields

        /// <summary>
        /// Enumeration that describes the Agito Segment Type
        /// </summary>
        public SegmentType Type { get; }

        /// <summary>
        /// Enumeration that describes the involved axes
        /// </summary>
        public InvolvedAxes InvolvedAxes { get; set; }

        /// <summary>
        /// Returns the Segment type using the Agito definition of type (0x(type)(ABCDEF))
        /// </summary>
        public int EncryptedType => Utils.CalculateEncryptedType(this.Type, this.InvolvedAxes);

        /// <summary>
        /// Return Parameters list assigned to segment
        /// </summary>
        public List<int> Parameters { get; set; }

        /// <summary>
        /// Return number of elements on the parameters list
        /// </summary>
        public int Size => Parameters.Count;

        /// <summary>
        /// Returns string description of Segment Type
        /// </summary>
        public string Description => TypeToDescription[Type];

        /// <summary>
        /// boolean flag that checks if segment is Motion type as defined by Agito, if true this segment last parameter is EndVelocity.
        /// </summary>
        public bool isMotion { get; } = false;

        /// <summary>
        /// boolean flag that checks if segment allows continous motion, if false this segment requires previous pushed segment to have EndVelocity = 0;
        /// </summary>
        public bool isMotionBlocking { get; } = false;

        /// <summary>
        /// If isMotion == true hence the last parameter is end velocity, if not motion this will return null
        /// </summary>
        public int? EndVelocity
        {
            get { return isMotion ? (int?) Parameters.Last() : null; }
            set
            {
                if (isMotion)
                {
                    if (Size == 0)
                        throw new MemberAccessException(
                            "There are no items on ACNCSegment.Parameter list to assign EndVelocity property");
                    if (!value.HasValue)
                        throw new ArgumentNullException("EndVelocity do not accept Null as value");
                    Parameters[Size - 1] = (int) value;
                }
                else
                    throw new InvalidOperationException(
                        $"Not posible to assign End Velocity to No Motion type to {Description} segment");
            }
        }

        #endregion

        #region Constructor


        /// <summary>
        /// Overloaded constructor that takes encrypted type from Agito definition
        /// </summary>
        /// <param name="encryptedType"></param>
        public CNCSegment(int encryptedType)
        {
            Type = Utils.GetSegmentType(encryptedType);
            InvolvedAxes = Utils.GetInvolvedAxes(encryptedType);
            Parameters = new List<int>();
            var motionFlags = Utils.GetAgitoMotionFlags(Type);
            isMotion = motionFlags.Item1;
            isMotionBlocking = motionFlags.Item2;

        }

        /// <summary>
        /// Overloaded Constructor with Enumerated <paramref name="type"/> and optional <paramref name="involvedAxes"/>
        /// </summary>
        /// <param name="type"></param>
        /// <param name="involvedAxes"></param>
        public CNCSegment(SegmentType type, InvolvedAxes involvedAxes = InvolvedAxes.None)
        {
            Type = type;
            Parameters = new List<int>();
            InvolvedAxes = involvedAxes;
            var motionFlags = Utils.GetAgitoMotionFlags(Type);
            isMotion = motionFlags.Item1;
            isMotionBlocking = motionFlags.Item2;
        }

        /// <summary>
        /// Overloaded Constructor with Enumerated <paramref name="type"/> and <paramref name="parameters"/> and optional <paramref name="involvedAxes"/>
        /// </summary>
        /// <param name="type"></param>
        /// <param name="parameters"></param>
        /// <param name="involvedAxes"></param>
        public CNCSegment(SegmentType type, List<int> parameters, InvolvedAxes involvedAxes = InvolvedAxes.None)
        {
            Type = type;
            InvolvedAxes = involvedAxes;
            Parameters = parameters;
            var motionFlags = Utils.GetAgitoMotionFlags(Type);
            isMotion = motionFlags.Item1;
            isMotionBlocking = motionFlags.Item2;
        }

        /// <summary>
        /// Overloaded Constructor that accepts encrypted <paramref name="encryptedType"/> with involved axis and <paramref name="parameters"/>
        /// </summary>
        /// <param name="encryptedType"></param>
        /// <param name="parameters"></param>
        public CNCSegment(int encryptedType, List<int> parameters) : this(encryptedType)
        {
            Parameters = parameters;
        }

        #endregion






        #region ExtraMethods
        private static Dictionary<SegmentType, string> TypeToDescription = new Dictionary<SegmentType, string>
            {
                {SegmentType.T1_LinearMotion, "Linear motion"},
                {SegmentType.T2_ArcMotion, "ARC motion"},
                {SegmentType.T3_HelixMotion, "Helix motion"},
                {SegmentType.T4_Delay, "Delay"},
                {SegmentType.T5_SetVectorParams, "Set vector parameters"},
                {SegmentType.T6_SetCornerParams, "Set corner parameters"},
                {SegmentType.T7_SetInitialPositions, "Set initial positions"},
                {SegmentType.T8_WriteDOutPort, "Write to Discrete Outputs"},
                {SegmentType.T9_WriteToArray, "Write to GenData[] or UserParam[]"},
                {SegmentType.T10_RelativeAbsolute, "Set Relative/Absolute mode"},
                {SegmentType.T11_SetCoordinateOffsets, "Set tool coordinate offset"},
                {SegmentType.T12_WaitUsingUserArray, "Wait using User Array segment"},
                {SegmentType.T13_SetPositions, "Set(Assign) Positions"},
                {SegmentType.T14_AutomaticCornerMotion, "Automatic Corner Motion"},
                {SegmentType.T15_SetMaximalVelocityJumpParams, "Set max velocity jump parameters"},
                {SegmentType.T16_SetAxesMaximalAccelerations, "Set max accelerations"},
                {SegmentType.T17_MultipleWriteToUserArray, "Multiple write to UserArray"},
                {SegmentType.T18_MultipleWriteToUserArrayAndWait, "Multiple write to User Array and Wait" }

            };



        #endregion

    }

}


