using System;

namespace Essentium3D.Agito.Domain
{
    [Flags]
    public enum GroupMask
    {
        All = GenStat | MotorStat | ProgStat | CncStat | CiStat | PwrStat | RefStat | EvntStat | UsrParam,//511,
        GenStat     = 1 << 0, //= 1,
        MotorStat   = 1 << 1, //= 2,
        ProgStat    = 1 << 2, //= 4,
        CncStat     = 1 << 3, //= 8,
        CiStat      = 1 << 4, //= 16,
        PwrStat     = 1 << 5, //= 32,
        RefStat     = 1 << 6, //= 64,
        EvntStat    = 1 << 7, //= 128,
        UsrParam    = 1 << 8, //= 256
    };

}
