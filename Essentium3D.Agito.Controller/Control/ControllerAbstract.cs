using AAComm.Services;
using AAComm.Shared;
using Essentium.Converter;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using Essentium3D.Agito.Wrapper.Axis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Wrapper.Control
{
    public abstract class ControllerAbstract
    {
        internal ControllerAbstract(int type, string ipAddress)
        {
            IpAddress = ipAddress;
            Messenger = new Messenger(type, ipAddress);



        }

        internal CNC CNC { get; private set; }
        public AllStatData AllStat { get; private set; }
        public Messenger Messenger { get; }
        public abstract List<Base> AllAxes { get; }
        public abstract List<Base> CNCAxes { get; }

        internal string IpAddress { get; }
        internal bool Connected { get { return Messenger.IsConnected; } }




        internal bool Connect(string connectionName, int attempts = 10)
        {
            bool forceAboutData = false;
            for (int i = 1; i <= attempts; i++)
            {
                ConnectResult connectResult = Messenger.Connect(connectionName, forceAboutData);

                switch (connectResult)
                {
                    case ConnectResult.Success:
                        Console.WriteLine($"Successful Connection to { connectionName } Controller at address {IpAddress}");
                        Task.Run(() =>
                        {
                            
                            CreatePorts();
                            GenerateAllStat();
                            CreateCNC();
                        });
                        return true;
                    case ConnectResult.AlreadyConnected:
                        Console.WriteLine($"Already exist a connection to { connectionName } Controller at address {IpAddress}");
                        return true;
                    case ConnectResult.AACommServerNotRunning:
                        Console.WriteLine("Server not running, Start server in progress...");
                        StartServer("");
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
                        Console.WriteLine($"Connection to { connectionName } Controller at address {IpAddress} does not work correctly, ({connectResult.ToString()})");
                        throw new AAConnectionException(connectResult);
                }

            }
            return false;
        }
        public abstract void CreatePorts();
        private void CreateCNC()
        {
            CNC = new CNC(Messenger);
        }
        internal void Disconnect()
        {
            Messenger.Disconnect();
        }
        internal void CloserServer()
        {
            Messenger.CloserServer();
        }
        internal void SendRegister(string register)
        {

            Messenger.SendMessage(register, MessageType.Regular);

        }
        internal void SendRegister(Action<object, AACommEventArgs> functionToDo, string register)
        {

            Messenger.SendMessage(functionToDo, register, MessageType.Regular);

        }
        internal void GenerateAllStat()
        {
            if (Connected)
            {
                var message = $"AAllStat[{GetAxesMask()}],{(int)GroupMask.All}";
                Messenger.SendMessage(OnAllstatIsCalled, message, MessageType.About);
            }
        }
        internal string StartServer(string path)
        {
            return Messenger.StartServer(path);
        }
        private int GetAxesMask()
        {
            int axesMask = 0;
            foreach (var axis in AllAxes)
            {
                int mask = 0x1 << ((int)axis.Id - 65);
                axesMask |= mask;
            }

            return axesMask;
        }



        #region Call Back
        private void OnAllstatIsCalled(object arg1, AACommEventArgs response)
        {
            if (!response.IsError)
            {
                AllStat = new AllStatInterpreter()
                .ParseAllStatData(GetAxesMask(),
                    Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);
                // TODO: Check fault, if exist throw abort, if posible stop machine
                // TODO: check Axis Limits
                // TODO: Sensors and periferic
                // 
                GenerateAllStat();
            }

        }
        #endregion
    }
}