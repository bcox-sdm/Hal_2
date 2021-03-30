using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    //TODO: Move to Builder Domain after moving GcodeConversion
    public enum ParkArgs
    {
        X = 0,
        Y = 1,
        Z = 2,
        E = 3,
        XYSpeed = 4,
        ZSpeed = 5,
        ESpeed = 6,
    }
}
