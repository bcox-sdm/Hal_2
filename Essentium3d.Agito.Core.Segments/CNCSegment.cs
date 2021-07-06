//#define SUPPORT_GNODE
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Core.Segments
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
        public List<PortId> InvolvedAxes { get; set; }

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
        public string Description => Utils.TypeToDescription[Type];

        /// <summary>
        /// boolean flag that checks if segment is Motion type as defined by Agito, if true this segment last parameter is EndVelocity.
        /// </summary>
        public bool isMotion { get; } = false;

        /// <summary>
        /// boolean flag that checks if segment allows continuous motion, if false this segment requires previous pushed segment to have EndVelocity = 0;
        /// </summary>
        public bool isMotionBlocking { get; } = false;

        /// <summary>
        /// If isMotion == true hence the last parameter is end velocity, if not motion this will return null
        /// </summary>
        public int? EndVelocity
        {
            get => isMotion ? (int?) Parameters.Last() : null;
            set
            {
                if (isMotion)
                {
                    if (Size == 0)
                        throw new MemberAccessException(
                            "There are no items on CNCSegment.Parameter list to assign EndVelocity property");
                    if (!value.HasValue)
                        throw new ArgumentNullException("EndVelocity do not accept Null as value");
                    Parameters[Size - 1] = (int) value;
                }
                else
                    throw new InvalidOperationException(
                        $"Not possible to assign End Velocity to No Motion type to {Description} segment");
            }
        }

        public int? Speed
        {
            get => isMotion ? (int?) Parameters[Size - 2] : null;
            set
            {
                if (isMotion)
                {
                    if (Size == 0)
                        throw new MemberAccessException(
                            "There are no items on CNCSegment.Parameter list to assign Speed property");
                    if (!value.HasValue)
                        throw new ArgumentNullException("Speed do not accept Null as value");
                    Parameters[Size - 2] = (int) value;
                }
                else
                    throw new InvalidOperationException(
                        $"Not possible to assign Speed to No Motion type to {Description} segment");
            }
        }

        public string GcodeSource { get; set; } = "";

        public int GcodeLine { get; set; }

        
        public int SegmentID { get; set; }
        public int[] TargetPositions { get; internal set; } = null;

        #endregion

        #region Constructors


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
        public CNCSegment(SegmentType type, List<PortId> involvedAxes = null)
        {
            Type = type;
            Parameters = new List<int>();
            InvolvedAxes = involvedAxes ?? new List<PortId>();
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
        public CNCSegment(SegmentType type, List<int> parameters, List<PortId> involvedAxes = null)
        {
            Type = type;
            InvolvedAxes = involvedAxes ?? new List<PortId>();
            Parameters = parameters ?? new List<int>();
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
            Parameters = parameters ?? new List<int>();
        }

        #endregion

        public string ToUserProgram()
        {
            StringBuilder sb = new StringBuilder();
            if (this.GcodeSource.Length > 0)
                sb.AppendLine($"//Gcode: {this.GcodeSource}");
            sb.AppendLine($"//Type{this.Type}: {this.Description}");
            sb.Append($"//Involved Axes: ");
            this.InvolvedAxes.ForEach(a => sb.Append($"{a},"));
            sb.Append($"\n");
            sb.AppendLine($"//{CNCSegmentTypes.GetTypeParametersDescription(this.Type)}");
            sb.AppendLine($"ACNCAPushType,{this.EncryptedType}");
            foreach (int parameter in this.Parameters)
            {
                sb.AppendLine($"ACNCAPushParam,{parameter}");
            }
            return sb.ToString();
        }

    }

}


