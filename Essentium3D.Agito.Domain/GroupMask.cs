using System;

namespace Essentium3D.Agito.Domain
{
    [Flags]
    public enum GroupMask
    {
        All = GenStat | MotorStat | ProgStat | CncStat | CiStat | PwrStat | RefStat | EvntStat | UsrParam,//511,
        GenStat = 1,
        MotorStat = 2,
        ProgStat = 4,
        CncStat = 8,
        CiStat = 16,
        PwrStat = 32,
        RefStat = 64,
        EvntStat = 128,
        UsrParam = 256
    };

}
