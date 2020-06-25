using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// From Agito Table InTargtStat
    /// </summary>
    public enum InTargetStatType
    {
        MOTOR_OFF = 0,
        MOTOR_ON = 1,
        IN_MOTION = 2,
        WAITING_INTARGETTIME_ELAPSED = 3,
        TARGET_REACHED = 4
    }
}
