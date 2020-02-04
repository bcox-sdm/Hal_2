using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public enum ExtruderMotionModeType
    {
        PTP = 1,
        SYNC = 2,
        DISABLE = 3,
        SET_POSITION = 4,
        STANDBY = -1
    }
}
