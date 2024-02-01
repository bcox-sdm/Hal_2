using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Enums
{
    public enum MainTrigger
    {
        ABORT,
        INITIALIZED,
        CONNECT,
        CONNECT_ERROR,
        ENABLE_HV,
        COMMUTATE,
        HOME,
        RECOVER,
        JOG,
        GO_TO_STANDBY,
        GO_TO_MAINTENANCE,
        EXIT_MAINTENANCE,
        CALIBRATE,
        PRINT,
        READY_TO_PRINT,
        PAUSE,
        PAUSE_DONE,
        CANCEL,
        RESUME,
        RESUME_DONE,
        PRINT_DONE,
        SHUTDOWN,
        GO_TO_RECOVERY,
        RECOVER_RUNOUT,
        CANTRECOVER_RUNOUT,
    }
}
