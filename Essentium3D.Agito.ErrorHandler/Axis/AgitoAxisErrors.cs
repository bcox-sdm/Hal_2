using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.ErrorHandler.Axis
{
    static class AgitoAxisErrors
    {

        public static readonly Dictionary<uint, string> Error = new Dictionary<uint, string>()
        {
            { 0    ,  "No fault has occurred" },
            {1001  ,  "Abort signal was detected" },
            {1002  ,  "Short from motor phase to ground" },
            {1003  ,  "The encoder is disconnected" },
            {1004  ,  "FPGA watchdog not received" },
            {1005  ,  "PWM dead time too short" },
            {1006  ,  "Hall input disconnected" },
            {1007  ,  "Motor is stuck" },
            {1008  ,  "Bus Voltage too high" },
            {1009  ,  "Bus Voltage too low" },
            {1010  ,  "Logic Voltage too high" },
            {1011  ,  "Logic Voltage too low" },
            {1012  ,  "Bus current too high" },
            {1013  ,  "Phase A current too high" },
            {1014  ,  "Phase B current too high" },
            {1015  ,  "Phase C current too high" },
            {1016  ,  "Motor current too high" },
            {1017  ,  "Driver power exceeds limit" },
            {1018  ,  "IPM temperature too high" },
            {1019  ,  "Velocity too high" },
            {1020  ,  "Position error exceeds limit" },
            {1021  ,  "Velocity error exceeds limit" },
            {1022  ,  "CPU temperature too high" },
            {1023  ,  "Bus Voltage too high - exceed absolute limitation" },
            {1024  ,  "STO1 activated" },
            {1025  ,  "Over current detected" },
            {1026  ,  "Auxiliary encoder disconnected" },
            {1027  ,  "IPM fault" },
            {1028  ,  "The selected encoder type is currently not supported" },
            {1029  ,  "The selected auxiliary encoder type is currently not supported" },
            {1034  ,  "STO2 activated or internal amp. power failure, Motion ended: Unexpected Motor Off" }
        };
    }
}
