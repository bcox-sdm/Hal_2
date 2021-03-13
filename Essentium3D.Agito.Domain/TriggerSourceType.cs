using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    [Flags]
    public enum TriggerSourceType
    {
        SOURCE_T0 = 1 << 0,
        SOURCE_T1 = 1 << 1,
        SOURCE_CALIBRATION = 1 << 2,
        SOURCE_ZMIN = 1 << 3
    }
}
