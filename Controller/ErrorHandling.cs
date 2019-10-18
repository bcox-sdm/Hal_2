using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium
{
    namespace Control
    {
        public class ErrorCodes : Object
        {
            public const uint AACommErrors = 10000;
            // TODO Add level of Severity to Dictionary
            // TODO Essentium error code
            // TODO Area of error
            // TODO Add method to process errors code

            public static readonly Dictionary<AAComm.Shared.ConnectResult, String> AAconnectionError = new Dictionary<AAComm.Shared.ConnectResult, String>()
        {
            {AAComm.Shared.ConnectResult.AACommServerNotRunning, "AACommServer is NOT running." },
            {AAComm.Shared.ConnectResult.FailControllerType, "connection error - bad controller reply to AIdentity[1]" },
            {AAComm.Shared.ConnectResult.FailIdentity, "connection error - timeout reading controller Identity data" },
            {AAComm.Shared.ConnectResult.FailIOOperation, "system IO read/write failure" },
            {AAComm.Shared.ConnectResult.FailOpenCommHandler, "communications error - failed sending the 'Open' command to AACommServer"},
            {AAComm.Shared.ConnectResult.FailOpenSocket, "system error - failed opening communications socket"},
            {AAComm.Shared.ConnectResult.InvalidConnectionData, "invalid connection data object was passed"},
            {AAComm.Shared.ConnectResult.InvalidControllerType, "connection error - connected controller doesn't match the controller type within ConnectionData"},
            {AAComm.Shared.ConnectResult.RequiredConnectionUnavailable, "the connection channel specified in ConnectionData is unavailable"},
            {AAComm.Shared.ConnectResult.AlreadyConnected, "Device already connected"},
            {AAComm.Shared.ConnectResult.Success, "indicates operation successfull" },
            {AAComm.Shared.ConnectResult.CorruptAboutFile, "indicates a problem with reading/parsing the controller \"About\" data." +
                            " it's possible to try call the Connect(ConnectionData, Boolean) method with \"forceAboutData = true\" " },
            {AAComm.Shared.ConnectResult.FailRS232ClearBuffer, "communications error - failed clearing RS-232 buffer" },
            {AAComm.Shared.ConnectResult.FailControllerInBootMode , "connection error - the controller is in boot mode" },
            {AAComm.Shared.ConnectResult.FailRS232CableType, "connection error - bad controller reply to AIdentity[22]" },
            {AAComm.Shared.ConnectResult.FailCANDelay, "connection error - bad controller reply to setting ACANDelay" },
            {AAComm.Shared.ConnectResult.FailAboutData, "connection error - failed reading/parsing controller reply to About message" },
            {AAComm.Shared.ConnectResult.CANLibMissing , "environment error - canlibCLSNET.dll CAN library is missing" }
        };

            public static readonly Dictionary<uint, String> AAaxisFaults = new Dictionary<uint, String>()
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
            {1029  ,  "The selected auxiliary encoder type is currently not supported" }
        };

        }


        public class AAConnectionException : Exception
        {
            /// <summary>
            /// Errors related to connection to AAcontroller are assigned to 10000 + AAComm.Shared.ConnectResult
            /// </summary>
            /// 
            public SeverityType Severity { get; }
            public AAComm.Shared.ConnectResult ConnectResult { get; }
            public uint ErrorCode { get; }
            //public AAConnectionException() : base() { }
            //public AAConnectionException(string message) : base(message) { }
            //public AAConnectionException(string message, System.Exception inner) : base(message, inner) { }
            public AAConnectionException(AAComm.Shared.ConnectResult connectResult) : base()
            {
                ConnectResult = connectResult;
                ErrorCode = (uint)connectResult + ErrorCodes.AACommErrors;
            }

            public AAConnectionException(AAComm.Shared.ConnectResult connectResult, string message) : base(message)
            {
                ConnectResult = connectResult;
                ErrorCode = (uint)connectResult + ErrorCodes.AACommErrors;
            }

            public AAConnectionException(AAComm.Shared.ConnectResult connectResult, string message, System.Exception inner) : base(message, inner)
            {
                ConnectResult = connectResult;
                ErrorCode = (uint)connectResult + ErrorCodes.AACommErrors;
            }

            public override string ToString()// Replace with Struct that holds both message
            {
                if (string.IsNullOrEmpty(Message))
                    return ErrorCodes.AAconnectionError[ConnectResult];
                else
                    return "Connection Exception Message:" + ErrorCodes.AAconnectionError[ConnectResult] + "\nBase Exception Message:" + Message;
            }


        }

        public class AAaxisException : Exception
        {
            /// <summary>
            /// Errors related to AAaxis are assigned to 10000 + code_val returned from *ConFlt
            /// </summary>
            public uint ErrorCode { get; }

            public AAaxisException(uint errorCode_val) : base()
            {
                ErrorCode = ErrorCodes.AACommErrors + errorCode_val;
            }

            public AAaxisException(uint errorCode_val, string message) : base(message)
            {
                ErrorCode = ErrorCodes.AACommErrors + errorCode_val;
            }

            public AAaxisException(uint errorCode_val, string message, System.Exception inner) : base(message, inner)
            {
                ErrorCode = ErrorCodes.AACommErrors + errorCode_val;
            }

            public override string ToString()
            {
                if (string.IsNullOrEmpty(Message))
                    return ErrorCodes.AAaxisFaults[ErrorCode - ErrorCodes.AACommErrors];
                else
                    return "Axis Exception Message:" + ErrorCodes.AAaxisFaults[ErrorCode - ErrorCodes.AACommErrors] + "\nBase Exception Message:" + Message;
            }

        }
    }
    

    /*
     MotionReason
        0 	Current motion still not ended or Motion Ended normally 
        1 	Motion ended due to Stop command 
        2 	Motion ended due to Abort command 
        3 	Motion ended due to StopRep command 
        4 	Motion ended due to reverse limit switch detection 
        5 	Motion ended due to forward limit switch detection 
        6 	Motion ended due to reverse software limit 
        7 	Motion ended due to forward software limit 
        8 	Motion ended due to motor disable 
        9 	Motion ended due to a StopECAM command (for ECAM motions only) 
        10 	Motion ended due to a StopFIFO command (for FIFO motions only) 
        11 	Motion ended due to detected index (for Jogging only) 
     */
}
