using AAComm.Shared;
using System.Collections.Generic;

namespace Essentium3D.Agito.ErrorHandler.Connection
{
    public static class AgitoConnectionError
    {
        public static readonly Dictionary<ConnectResult, string> Error = new Dictionary<ConnectResult, string>()
        {
            {ConnectResult.AACommServerNotRunning, "AACommServer is NOT running." },
            {ConnectResult.FailControllerType, "connection error - bad controller reply to AIdentity[1]" },
            {ConnectResult.FailIdentity, "connection error - timeout reading controller Identity data" },
            {ConnectResult.FailIOOperation, "system IO read/write failure" },
            {ConnectResult.FailOpenCommHandler, "communications error - failed sending the 'Open' command to AACommServer"},
            //{ConnectResult.FailOpenSocket, "system error - failed opening communications socket"},
            {ConnectResult.InvalidConnectionData, "invalid connection data object was passed"},
            {ConnectResult.InvalidControllerType, "connection error - connected controller doesn't match the controller type within ConnectionData"},
            {ConnectResult.RequiredConnectionUnavailable, "the connection channel specified in ConnectionData is unavailable"},
            {ConnectResult.AlreadyConnected, "Device already connected"},
            {ConnectResult.Success, "indicates operation successfull" },
            {ConnectResult.CorruptAboutFile, "indicates a problem with reading/parsing the controller \"About\" data." +
                            " it's possible to try call the Connect(ConnectionData, Boolean) method with \"forceAboutData = true\" " },
            {ConnectResult.FailRS232ClearBuffer, "communications error - failed clearing RS-232 buffer" },
            {ConnectResult.FailControllerInBootMode , "connection error - the controller is in boot mode" },
            {ConnectResult.FailRS232CableType, "connection error - bad controller reply to AIdentity[22]" },
            {ConnectResult.FailCANDelay, "connection error - bad controller reply to setting ACANDelay" },
            {ConnectResult.FailAboutData, "connection error - failed reading/parsing controller reply to About message" },
            {ConnectResult.CANLibMissing , "environment error - canlibCLSNET.dll CAN library is missing" }
        };
    }
}
