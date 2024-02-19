using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.Enums
{
    public enum SmartFeederErrorCodes
    {
        CONNECTION_FAILED,
        FILAMENT_RUNOUT,
        FILAMENT_LOAD_TIMEOUT,
        FILAMENT_UNLOAD_TIMEOUT,
        THERMAL_RUNAWAY,
        TORQUE_ERROR,
        SMARTFEEDER_CLEARCORE_DISCONNECTED,
        CANISTER_INITIALIZATION_FAILED,
        CANISTER_INITIALIZATION_DONE,
        FILAMENT_BREAKAGE_DETECTED,
        VERSION_ERROR,
        FILAMENT_LOAD_CANCELLED,
        FILAMENT_UNLOAD_CANCELLED,
        CANISTER_OPEN,
    }
}
