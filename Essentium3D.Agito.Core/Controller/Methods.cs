using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Threading.Tasks;
using System.Collections;
namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {

        public void CreatePorts()
        {

        }

        public void Connect()
        {
            bool forceAboutData = false;
            ConnectResult connectResult = messenger.Connect(forceAboutData);
            switch (connectResult)
            {
                case ConnectResult.Success:
                    Console.WriteLine($"Successful Connection to { messenger.IpAddress } Controller at address {messenger.IpAddress}");
                    Task.Run(() =>
                    {
                        CreatePorts();
                        GenerateAllStat();
                        CreateCNC();
                    });

                    break;
                case ConnectResult.AlreadyConnected:
                    Console.WriteLine($"Already exist a connection to { messenger.IpAddress } Controller at address {messenger.IpAddress}");
                    break;
                case ConnectResult.AACommServerNotRunning:
                    Console.WriteLine("AAComm Server Not Running");
                    StartServer("");
                    Connect();
                    break;
                case ConnectResult.CorruptAboutFile:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.InvalidConnectionData:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.RequiredConnectionUnavailable:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailIOOperation:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailOpenSocket:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailOpenCommHandler:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailRS232ClearBuffer:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailControllerInBootMode:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailControllerType:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailRS232CableType:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailCANDelay:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailIdentity:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.FailAboutData:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.InvalidControllerType:
                    // TODO: create logic to handle this
                    break;
                case ConnectResult.CANLibMissing:
                    // TODO: create logic to handle this
                    break;
                default:
                    Console.WriteLine($"Connection to  {messenger.IpAddress} does not work correctly, ({connectResult.ToString()})");
                    throw new AAConnectionException(connectResult);
            }
        }
        public void Disconnect()
        {
            messenger.Disconnect();
        }
        public void CloserServer()
        {
            messenger.CloserServer();
        }
        public void SendRegister(string register)
        {

            messenger.SendMessage(register, MessageType.Regular);

        }
        public void SendRegister(Action<object, AACommEventArgs> functionToDo, string register)
        {

            messenger.SendMessage(functionToDo, register, MessageType.Regular);

        }

        private void GenerateAllStat()
        {
            if (IsConnected)
            {
                var message = $"AAllStat[{GetAxesMask()}],{(int)GroupMask.All}";
                messenger.SendMessage(OnAllstatIsCalled, message, MessageType.About);
            }
        }
        private string StartServer(string path)
        {
            Console.WriteLine("Start Server...");
            return messenger.StartServer(path);
        }
        private void CreateCNC()
        {
            CNC = new CNC(messenger);
        }
        private int GetAxesMask()
        {
            int axesMask = 0;
            foreach (var axis in AxesList)
            {
                int mask = 0x1 << ((int)axis.Id - 65);
                axesMask |= mask;
            }

            return axesMask;
        }

        public string GetRegisterCodeByName(string registerName)
        {
            return string.Empty;
        }
    }
}
