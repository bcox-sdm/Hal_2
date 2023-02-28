using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.StateMachine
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
        STAND_BY,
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
