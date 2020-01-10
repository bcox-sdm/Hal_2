using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.AgitoController.States
{
    public enum MainState
    {
        OFF,
        STARTING,
        STARTED,
        ABORTING,
        READY,
        RUNNING,
        BED_LEVELER,
        STOPING,
        RECOVERY,
        CONNECT,
        INIT_STARED,
        STANDBY,
        JOG_VEL,
        HALT,
        HOMING,
        TURNING_OFF,
        INIT_READY,
        STANDBY_READY,
        INIT_RUNNING,
        RUN,
        DOOR_OPEN,
        JOG_DIST,
        PARKING
    }
}
