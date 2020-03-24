using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.ErrorHandler.Axis
{
    public class AxisException : AgitoException
    {
        /// <summary>
        /// Errors related to AAaxis are assigned to 10000 + code_val returned from *ConFlt
        /// </summary>

        public AxisException(uint errorCode) : base()
        {
            ErrorCode =  errorCode;
        }

        public AxisException(uint errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        public AxisException(uint errorCode, string message, Exception inner) : base(message, inner)
        {
            ErrorCode = errorCode;
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(Message))
                return Error[ErrorCode];
            else
                return $"\nAxis Exception Message: {Error[ErrorCode]} \nBase Exception Message: {Message}";
        }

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
