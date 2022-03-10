
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Enumerations
{
    [Flags]
    public enum FuseError
    {
        NO_FUSE_ERROR = 0,
        TABLE_0 = 1 << 0,
        TABLE_1 = 1 << 1,
        GENERAL = TABLE_0 | TABLE_1
    }
}
