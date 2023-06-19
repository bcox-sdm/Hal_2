using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public enum MaintenanceModes
    {
        General = 0,
        NozzleSwap = 1,
        MaterialSwap = 2,
        BedPrepare = 3,
        WipeStation = 4
    }
}
