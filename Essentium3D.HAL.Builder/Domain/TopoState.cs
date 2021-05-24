using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain
{
    public enum TopoState
    {
        Disabled = 0,
        DisableHead = 1,
        Enabled = 2,
        SetToT0 = 3,
        SetToT1 = 4,
        WriteZeroMap = 5
    }
}
