using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Enum;
using Essentium3D.Agito.ErrorHandler.Register;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        
        public void Connect()
        {
            
            bool forceAboutData = false;
            ConnectResult connectResult = Messenger.Connect(forceAboutData);
            switch (connectResult)
            {
                case ConnectResult.Success:
                    ControllerType controllerType = (ControllerType) Messenger.AACommControllerType;
                    Logger.WriteLine($"Successful Connection to {Messenger.IpAddress}: {System.Enum.GetName(typeof(ControllerType),controllerType)} ");
                    Task.Run(() => { RequestAllStat(); });
                    break;
                case ConnectResult.AlreadyConnected:
                    Logger.WriteLine($"ConnectResult.AlreadyConnected: { Messenger.IpAddress }");
                    break;
                case ConnectResult.AACommServerNotRunning:
                case ConnectResult.InvalidControllerType:
                case ConnectResult.FailIdentity:
                case ConnectResult.FailControllerType:
                    Logger.WriteLine($"ConnectResult.FailControllerType: { Messenger.IpAddress }");
                    Logger.WriteLine($"Attempting to reconnect AACommServer...");
                    if (Messenger.RestartAACommServer())
                    {
                        Logger.WriteLine("AACommServer Restarted Succesfully");
                        connectResult = Messenger.Connect(forceAboutData);
                        if(connectResult == ConnectResult.Success)
                        {
                            controllerType = (ControllerType)Messenger.AACommControllerType;
                            Logger.WriteLine($"Successful Connection to {Messenger.IpAddress}: {System.Enum.GetName(typeof(ControllerType), controllerType)} ");
                            break;
                        }
                        else
                            Logger.WriteLine($"Connection to {Messenger.IpAddress} failed on Second Attempt, ({connectResult.ToString()})");
                        
                    }
                    else
                        Logger.WriteLine("Failed to Restart Server");
                    throw new AgitoConnectionException(connectResult);
                case ConnectResult.FailControllerInBootMode:
                case ConnectResult.CorruptAboutFile:
                case ConnectResult.InvalidConnectionData:
                case ConnectResult.RequiredConnectionUnavailable:
                case ConnectResult.FailIOOperation:
                case ConnectResult.FailOpenCommHandler:
                case ConnectResult.FailRS232ClearBuffer:
                case ConnectResult.FailRS232CableType:
                case ConnectResult.FailCANDelay:
                case ConnectResult.FailAboutData:
                case ConnectResult.CANLibMissing:
                    Logger.WriteLine($"{System.Enum.GetName(typeof(ConnectResult), connectResult)}: { Messenger.IpAddress }");
                    throw new AgitoConnectionException(connectResult);
                default:
                    Logger.WriteLine($"Connection to  {Messenger.IpAddress} does not work correctly, ({connectResult.ToString()})");
                    throw new AgitoConnectionException(connectResult);
            }
        }

        public void StartAllStatTimer()
        {
            this.AllStatTimer.Interval = this.AllStatRefreshPeriod;
            this.AllStatTimer.Start();
        }

        public void StopAllStatTimer()
        {
            this.AllStatTimer.Stop();
        }

        public void ResetAxes()
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            Messenger.Disconnect();
        }


        public void SendRegister(string register)
        {

            Messenger.SendMessage(new AACommMessage(OnSendRegisterIsCalled, register, MessageType.Regular));
            _sendRegisterInProgress = true;
            do
            {
            } while (_sendRegisterInProgress);
        }

        /// <summary>
        /// Returns register by using the Register name
        /// </summary>
        /// <param name="registerName"></param>
        /// <returns></returns>
        public string GetRegisterCodeByName(string registerName)
        {
            var register = RegistersList.Where(x => x.Name == registerName).FirstOrDefault();
            if (register == null)
               throw new RegisterException(REGISTER_ERRORS.NOT_FOUND);
            return register.ToString();
        }

        
    }
}
