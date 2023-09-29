using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.DeD.Enumerations
{
    /// <summary>
    /// Note these modes must synch with the modes specified in the user program and firmware
    /// </summary>
    public enum LaserMode
    {
        DISABLED = 0,
        DIRECT_MODE = 1,
        SYNC_MODE = 2,
        MANUAL_CONTROL = -1
    }
}
