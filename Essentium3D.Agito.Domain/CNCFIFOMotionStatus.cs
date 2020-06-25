using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// As defined in Agito Documentation
    /// </summary>
    [Flags]
    public enum CNCFIFOMotionStatus
    {
        IN_MOTION = 1 << 0,
        STOP_REQUEST = 1 << 3,
        STOP_CNC_REQUEST = 1 << 12
    }
}
