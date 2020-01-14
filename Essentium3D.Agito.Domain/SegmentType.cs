using System;
using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    public enum SegmentType
    {
        T1_LinearMotion = 1,
        T2_ArcMotion = 2,
        T3_HelixMotion = 3,
        T4_Delay = 4,
        T5_SetVectorParams = 5,
        T6_SetCornerParams = 6,
        T7_SetInitialPositions = 7,
        T8_WriteDOutPort = 8,
        T9_WriteToArray = 9,
        T10_RelativeAbsolute = 10,
        T11_SetCoordinateOffsets = 11,
        T12_WaitUsingUserArray = 12,
        T13_SetPositions = 13,
        T14_AutomaticCornerMotion = 14,
        T15_SetMaximalVelocityJumpParams = 15,
        T16_SetAxesMaximalAccelerations = 16,
        T17_MultipleWriteToUserArray = 17,
        T18_MultipleWriteToUserArrayAndWait = 18,
    }

}