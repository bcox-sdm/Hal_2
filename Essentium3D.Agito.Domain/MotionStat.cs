
using System;

namespace Essentium3D.Agito.Domain
{
    [Flags]
    public enum MotionStatusType
    {
        NotInMotion=0,
        InMotion=1,
        Waiting=2,
        InRepetitiveStop=4,
        StopRequested=8,
        InAcceleration=16,
        InDeceleration=32,
        WaitingForSmoothingToEnd=64,
        InECAM=128,
        InFIFOStop=254,
        InWaitForInput=512,
    }

}
