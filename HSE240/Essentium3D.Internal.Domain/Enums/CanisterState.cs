using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Enums
{
    public enum CanisterState
    {
        Empty,
        AutoMode,
        Preloaded,
        Loading,
        Loaded,
        Unloading,
        RunOutError,
        Jogging
    }
}
