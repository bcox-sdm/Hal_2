using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// As define in Agito Documentation
    /// </summary>
    [Flags]
    public enum LimitStatType
    {
        RLS = 1 << 0,
        FLS = 1 << 1
    }
}
