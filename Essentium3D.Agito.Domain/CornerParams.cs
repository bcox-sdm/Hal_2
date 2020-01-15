using System;
using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    public enum arcDirection
    {
        CCW = 0,
        CW = 1
    }
    public enum CornerType
    {
        Round = 1,
        ContinousAccel = 2
    }

    public enum CNCAEndSegMode
    {
        StandardError = 0,
        ForceZeroSpeed = 1
    }

    public enum VelocityJumpMode
    {
        Ignore = 0,
        ApplyJumpMode = 1
    }
}