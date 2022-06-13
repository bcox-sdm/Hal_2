using System;

namespace Essentium3D.Hse280.Enumerations
{
    [Flags]
    public enum HighVoltageFuseError
    {
        NO_FUSE_ERROR = 0,
        TABLE_0 = 1 << 0,
        TABLE_1 = 1 << 1,
        GENERAL = TABLE_0 | TABLE_1
    }
}
