using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// As defined in Agito Documentation for CNC_STATUS_CNC_FIFO_MEMBERS_AXES_INDEX
    /// </summary>
    [Flags]
    public enum CNCMemberAxes
    {
        A = 1 << 0,
        B = 1 << 1,
        C = 1 << 2,
        D = 1 << 3,
        E = 1 << 4,
        F = 1 << 5,
        G = 1 << 6,
        H = 1 << 7
    }
}
