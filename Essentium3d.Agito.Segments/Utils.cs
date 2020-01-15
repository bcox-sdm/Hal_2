using System;
using System.Runtime.Remoting.Channels;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments
{
    public static class Utils
    {
#warning 'HARD CODED Value for CurrentSupportedAxes!!!'

        /// <summary>
        /// WARNING: Hard coded value of number of axis
        /// </summary>
        internal const int CurrentSupportedAxes = 6;

        /// <summary>
        /// Converts to the format of Agito Segments which contains <paramref name="segmentType"/> and <paramref name="involvedAxes"/>
        /// </summary>
        /// <param name="segmentType"></param>
        /// <param name="involvedAxes"></param>
        /// <returns></returns>
        internal static int CalculateEncryptedType(SegmentType segmentType, InvolvedAxes involvedAxes)
        {
            // ACNCtype is: 0000 0001  0000   0001    0010     0011     1111     1111    
            //               type 1     a        b       c        d      e none   f none    
            int Type = (int)segmentType << 24;
            /*
             Type |= (int)InvolvedAxes.None;  
             Type &= (int)involvedAxes;  //Add involved axes
             */

            //involvedaxeslist.count is "6"
            for (int i = 0; i < CurrentSupportedAxes; ++i)
            {
                // selectedaxis is 'a', 'b', ..., or 0xf ("1111") if axis isn't participating (unavailable, "none", etc.)
                //Check from involvedAxes Enum
                int shiftmask = ((int)0x1 << i);
                bool isBitSet = ((int)involvedAxes & shiftmask) == shiftmask;

                // Create Axis ID based on Enum results
                int axisbits = isBitSet ? (int)i : 0xF;

                //set the axis bits at the correct position
                int shiftedaxis = axisbits << ((CurrentSupportedAxes - i - 1) * 4);
                Type |= shiftedaxis;
            }

            return Type;
        }


#if SUPPORT_GNODE
     
        /// <summary>
        /// Extracts the involved axis on the Gcode Line using <paramref name="gnode"/>.
        /// </summary>
        /// <param name="gnode"></param>
        /// <returns></returns>
        public static InvolvedAxes GetInvolvedAxes(Gnode gnode)
        {
            InvolvedAxes involvedAxes = InvolvedAxes.None;
            for (int i = Constants.X_AXIS; i <= Constants.Z_AXIS; i++)
                involvedAxes |= gnode.ArgsDictionary.ContainsKey(Constants.axisCodes[i]) ? (InvolvedAxes)(2 ^ i) : InvolvedAxes.None;
        return involvedAxes;
        }   
#endif


        /// <summary>
        /// Extracts the involved axis using the agito user param <paramref name="encryptedType"/>
        /// </summary>
        /// <param name="encryptedType"></param>
        /// <returns></returns>
        public static InvolvedAxes GetInvolvedAxes(int encryptedType)
        {
            InvolvedAxes involvedAxes = InvolvedAxes.None;
            for (int i = 0; i < CurrentSupportedAxes; ++i)
            {
                int axisMask = (int)0xF << ((CurrentSupportedAxes - i - 1) * 4);

                int axisValidation = (int)(i << ((CurrentSupportedAxes - i - 1) * 4));
                if ((axisMask & encryptedType) == axisValidation) //Check that is not 0xF
                    involvedAxes |= (InvolvedAxes)(0x1 << i);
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
        /// Return total count of involved axes.
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <returns></returns>
        public static int CountInvolvedAxes(InvolvedAxes involvedAxes)
        {
            if (involvedAxes == InvolvedAxes.None)
                return 0;
            uint value = (uint)involvedAxes;
            int count = 0;
            while (value != 0)
            {
                count++;
                value &= value - 1;
            }
            return count;
        }

        /// <summary>
        /// Returns True if number of InvolvedAxes matches the expected number
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="expectedNumber"></param>
        /// <returns></returns>
        public static bool CheckValidNumberOfAxes(InvolvedAxes involvedAxes, int expectedNumber) => CountInvolvedAxes(involvedAxes) == expectedNumber;

        /// <summary>
        /// Validation of correct Segment format like expected number of parameters and InvolvedAxes
        /// </summary>
        /// <param name="segment"></param>
        public static void ValidateSegment(CNCSegment segment)
        {
            switch (segment.Type)
            {
                case SegmentType.T1_LinearMotion:
                    if (CountInvolvedAxes(segment.InvolvedAxes) + 2 == segment.Parameters.Count ) return;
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
                    if (CountInvolvedAxes(segment.InvolvedAxes) == segment.Parameters.Count) return;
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
                    if (CountInvolvedAxes(segment.InvolvedAxes) == segment.Parameters.Count) return;
                    break;
                case SegmentType.T14_AutomaticCornerMotion:
                    if (Utils.CheckValidNumberOfAxes(segment.InvolvedAxes, 2) &&
                        segment.Parameters.Count == 10) return;
                    break;
                case SegmentType.T15_SetMaximalVelocityJumpParams:
                    if (CountInvolvedAxes(segment.InvolvedAxes) + 1 == segment.Parameters.Count) return;
                    break;
                case SegmentType.T16_SetAxesMaximalAccelerations:
                    if (CountInvolvedAxes(segment.InvolvedAxes)  == segment.Parameters.Count) return;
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
                                $" INVOLVED AXES:\n{segment.InvolvedAxes},\n" +
                                $" PARAMS:\n{string.Join("\n", segment.Parameters)}\n");
        }
    }
}
