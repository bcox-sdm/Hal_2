using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain.Canister
{
    public enum CanisterState
    {
        PrintReady = 1,
        Preloaded = 2,
        Error = 3,
        Empty = 4
    }
}
