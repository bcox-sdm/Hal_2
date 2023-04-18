using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Enumerations
{
    public enum TouchRoutineResult
    {
        Successful = 1,
        NotSuccessful = 0,
        TimeoutError = -1,
        SensorStuckError = -2,
        LimitError = -3
    }
}
