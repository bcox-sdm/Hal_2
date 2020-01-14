using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments
{
    public static class Utils
    {

#warning 'HARD CODED Value for AgitoAxes!!!'

        /// <summary>
        /// WARNING: Hard coded value of number of axis
        /// </summary>
        public const int AgitoAxes = 6;


        /// <summary>
        /// Converts to the format of Agito Segments which contains <paramref name="segmentType"/> and <paramref name="involvedAxes"/>
        /// </summary>
        /// <param name="segmentType"></param>
        /// <param name="involvedAxes"></param>
        /// <returns></returns>
        public static int CalculateEncryptedType(SegmentType segmentType, InvolvedAxes involvedAxes)
        {
            // ACNCtype is: 0000 0001  0000   0001    0010     0011     1111     1111    
            //               type 1     a        b       c        d      e none   f none    
            int Type = (int)segmentType << 24;
            /*
             Type |= (int)InvolvedAxes.None;  
             Type &= (int)involvedAxes;  //Add involved axes
             */

            //involvedaxeslist.count is "6"
            for (int i = 0; i < AgitoAxes; ++i)
            {
                // selectedaxis is 'a', 'b', ..., or 0xf ("1111") if axis isn't participating (unavailable, "none", etc.)
                //Check from involvedAxes Enum
                int shiftmask = ((int)0x1 << i);
                bool isBitSet = ((int)involvedAxes & shiftmask) == shiftmask;

                // Create Axis ID based on Enum results
                int axisbits = isBitSet ? (int)i : 0xF;

                //set the axis bits at the correct position
                int shiftedaxis = axisbits << ((AgitoAxes - i - 1) * 4);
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
            for (int i = 0; i < AgitoAxes; ++i)
            {
                int axisMask = (int)0xF << ((AgitoAxes - i - 1) * 4);

                int axisValidation = (int)(i << ((AgitoAxes - i - 1) * 4));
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
            bool isMotion = false;
            bool isMotionBlocking = false;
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
        public static bool CheckValidNumberOfAxes(InvolvedAxes involvedAxes, int expectedNumber)
        {
            return CountInvolvedAxes(involvedAxes) == expectedNumber;
        }
    }
}
