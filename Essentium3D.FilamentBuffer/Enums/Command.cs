using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.Enums
{
    public enum Command
    {
        // Controller Command
        GET_VERSION,
        TEST,
        ENABLE_DEBUG,
        // Canister Commands
        LOAD,
        STOP,
        UNLOAD,
        MOVE_STEPS,
        // Advance Commands
        JOG_UP,
        JOG_DOWN,
        // Sensor Reading
        GET_PRELOAD,
        GET_HEADSWITCH,
        // Error Handling
        RESET_MOTOR,

    }
}
