using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.Enums
{
    public enum Response
    {
        // General
        VERSION,
        TQP,
        HEART_BEAT,
        // Events
        PRELOADED,
        HEADSWITCH_PRESSED,
        RUNOUT,
        //Load Command Responses
        LOADING,
        LOAD_DONE,
        INVALID_LOAD,
        //Unload Command Responses
        UNLOADING,
        UNLOAD_DONE,
        INVALID_UNLOAD,
        // Move Steps Responses
        INVALID_MOVE_STEPS,
        //Stop Command Responses
        STOPPED,
        // Timeouts
        LOAD_TIMEOUT,
        UNLOAD_TIMEOUT,
        // Sensors
        PRELOAD_SENSOR,
        HEADSWITCH,
        // Advanced
        JOGGING,
        MOVING,
    }
}
