using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Segments
{
    public static class Utils
    {
        /// <summary>
        /// Dictionary to get description of Segment Type
        /// </summary>
        internal static Dictionary<SegmentType, string> TypeToDescription = new Dictionary<SegmentType, string>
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

        /// <summary>
        /// Maximum Number of supported Axis by Agito (Defined by Manufacturer)
        /// </summary>
        internal const int CncSupportedAxes = 6;

        /// <summary>
        /// Converts to the format of Agito Segments which contains <paramref name="segmentType"/> and <paramref name="involvedAxes"/>
        /// </summary>
        /// <param name="segmentType"></param>
        /// <param name="involvedAxes"></param>
        /// <returns></returns>
        internal static int CalculateEncryptedType(SegmentType segmentType, List<PortId> involvedAxes)
        {
            /*
             * Example 1:
             * 0x 01 0 1 2 3 F F  = {Type 1} {A} {B} {C} {D} None None
             * Example 2:
             * 0x 11 F F F F F F  = {Type 15} None None None None None None
             * Example 3:
             * 0x 01 F F F F F F  = {Type 1} {C} None None None None None
             */

            // Check for error in number of involved axes
            involvedAxes = involvedAxes ?? new List<PortId>();
            // Copy list to avoid modifications to original list
            var copyList = new List<PortId>(involvedAxes);

            if (copyList.Count > CncSupportedAxes)
                throw new ArgumentException($"Invalid number of involved Axes, " +
                                            $"maximum is {CncSupportedAxes}, " +
                                            $"actual is: {copyList.Count}");

            // Complete involved of axes to CNC_Supported_Axes
            while (copyList.Count < CncSupportedAxes)
                copyList.Add(PortId.None);

            // Build encrypted type
            int Type = (int)segmentType << 24;
            for(int i = 0; i< CncSupportedAxes; ++i)
            {
                //set the axis bits at the correct position
                int shiftedAxis = (int)copyList[i] << ((CncSupportedAxes - i - 1) * 4);
                Type |= shiftedAxis;
            }

            return Type;
        }


#if SUPPORT_GNODE
     
        /// <summary>
        /// Extracts the involved axis on the Gcode Line using <paramref name="gnode"/>.
        /// </summary>
        /// <param name="gnode"></param>
        /// <returns></returns>
        public static InvolvedAxes GetInvolvedAxes(Gnode.Gnode gnode)
        {
            InvolvedAxes involvedAxes = InvolvedAxes.None;
            for (int i = Constants.X_AXIS; i <= Constants.Z_AXIS; i++)
                involvedAxes |= gnode.Arguments.ContainsKey(Constants.axisCodes[i]) ? (InvolvedAxes)(2 ^ i) : InvolvedAxes.None;
        return involvedAxes;
        }   
#endif


        /// <summary>
        /// Extracts the involved axis using the agito user param <paramref name="encryptedType"/>
        /// </summary>
        /// <param name="encryptedType"></param>
        /// <returns></returns>
        public static List<PortId> GetInvolvedAxes(int encryptedType)
        {
            List<PortId> involvedAxes = new List<PortId>();
            for (int i = 0; i < CncSupportedAxes; ++i)
            {
                int axisMask = (int)PortId.None << ((CncSupportedAxes - i - 1) * 4);

                int axisId = (axisMask & encryptedType) >> ((CncSupportedAxes - i - 1) * 4);

                if (axisId != (int)PortId.None) //Check that is not 0xF
                    involvedAxes.Add((PortId)axisId);
            }
            return involvedAxes;
        }

        /// <summary>
        /// Convert encrypted Agito type to SegmentType enumeration.
        /// </summary>
        /// <param name="encryptedType"></param>
        /// <returns></returns>
        public static SegmentType GetSegmentType(int encryptedType)
        {
            uint maskType = 0xFF000000;
            maskType &= (uint)encryptedType;
            maskType >>= 24;
            return (SegmentType)maskType;
        }

        /// <summary>
        /// Returns Tuple(isMotion, isMotionBlocking) based on Agito SegmentType.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Tuple<bool, bool> GetAgitoMotionFlags(SegmentType type)
        {
            var isMotion = false;
            var isMotionBlocking = false;
            // Assign isMotion flag
            switch (type)
            {
                case SegmentType.T1_LinearMotion:
                case SegmentType.T2_ArcMotion:
                case SegmentType.T3_HelixMotion:
                case SegmentType.T14_AutomaticCornerMotion:
                    isMotion = true;
                    isMotionBlocking = false;
                    break;
                default:
                    isMotion = false;
                    // Assign isMotionBlocking flag
                    switch (type)
                    {
                        case SegmentType.T4_Delay:
                        case SegmentType.T7_SetInitialPositions:
                        case SegmentType.T10_RelativeAbsolute:
                        case SegmentType.T11_SetCoordinateOffsets:
                        case SegmentType.T12_WaitUsingUserArray:
                        case SegmentType.T13_SetPositions:
                        case SegmentType.T18_MultipleWriteToUserArrayAndWait:
                            isMotionBlocking = true;
                            break;
                        default:
                            isMotionBlocking = false;
                            break;
                    }
                    break;
            }
            return new Tuple<bool, bool>(isMotion, isMotionBlocking);
        }

        /// <summary>
        /// Returns True if number of InvolvedAxes matches the expected number
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="expectedNumber"></param>
        /// <returns></returns>
        public static bool CheckValidNumberOfAxes(List<PortId> involvedAxes, int expectedNumber) => (involvedAxes?.Count ?? 0) == expectedNumber;

        /// <summary>
        /// Validation of correct Segment format like expected number of parameters and InvolvedAxes
        /// </summary>
        /// <param name="segment"></param>
        public static void ValidateSegment(CNCSegment segment)
        {
            switch (segment.Type)
            {
                case SegmentType.T1_LinearMotion:
                    if ((segment.InvolvedAxes?.Count ?? 0) + 2 == segment.Parameters.Count ) return;
                    break;
                case SegmentType.T2_ArcMotion:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 2) &&
                        segment.Parameters.Count == 10) return;
                    break;
                case SegmentType.T3_HelixMotion:
                    throw new NotImplementedException();
                case SegmentType.T4_Delay:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 1) return;
                    break;
                case SegmentType.T5_SetVectorParams:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 4) return;
                    break;
                case SegmentType.T6_SetCornerParams:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 6) return;
                    break;
                case SegmentType.T7_SetInitialPositions:
                    if ((segment.InvolvedAxes?.Count ?? 0) == segment.Parameters.Count) return;
                    break;
                case SegmentType.T8_WriteDOutPort:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 2) return;
                    break;
                case SegmentType.T9_WriteToArray:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 4) return;
                    break;
                case SegmentType.T10_RelativeAbsolute:
                case SegmentType.T11_SetCoordinateOffsets:
                    throw new NotImplementedException();
                case SegmentType.T12_WaitUsingUserArray:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 5) return;
                    break;
                case SegmentType.T13_SetPositions:
                    if ((segment.InvolvedAxes?.Count ?? 0) == segment.Parameters.Count) return;
                    break;
                case SegmentType.T14_AutomaticCornerMotion:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 2) &&
                        segment.Parameters.Count == 10) return;
                    break;
                case SegmentType.T15_SetMaximalVelocityJumpParams:
                    if ((segment.InvolvedAxes?.Count ?? 0) + 1 == segment.Parameters.Count) return;
                    break;
                case SegmentType.T16_SetAxesMaximalAccelerations:
                    if ((segment.InvolvedAxes?.Count ?? 0)  == segment.Parameters.Count) return;
                    break;
                case SegmentType.T17_MultipleWriteToUserArray:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 7) return;
                    break;
                case SegmentType.T18_MultipleWriteToUserArrayAndWait:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 0) &&
                        segment.Parameters.Count == 10) return;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            throw new Exception($"AGITO_EXCEPTION: Incorrect Format of Segment,\n" +
                                $" ENCRYPTED TYPE:\n{segment.EncryptedType},\n" +
                                $" SEGMENT TYPE:\n{segment.Type},\n" +
                                $" INVOLVED AXES:\n{string.Join("", segment.InvolvedAxes)},\n" +
                                $" PARAMS:\n{string.Join("\n", segment.Parameters)}\n");
        }




    }
}
