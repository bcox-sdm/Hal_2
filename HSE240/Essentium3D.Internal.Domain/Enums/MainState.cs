using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Enums
{
    public enum MainState
    {
        SHUTTING_DOWN,
        INITIALIZING,
        DISCONNECTED,
        CONNECTING,
        RECONNECTING,
        ENABLING,
        COMMUTATING,
        HOMING,
        JOGGING,
        STANDBY,
        MAINTENANCE,
        CALIBRATING,
        PRINTING,
        POSTPRINTING,
        PAUSED,
        RECOVERING,
        RESUMING,
        PREHEATING
    }
}
