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
using System.Threading;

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

        /// <summary>
        /// Reset will perform a software reset of the controller.
        /// All the processes will start the same as during power up.
        /// All the parameters that are saved in flash will be reloaded from flash and override their current values.Any parameters that are not saved to flash will have their default values.
        /// </summary>

        public void ResetController()
        {
            Logger.WriteLine($"Reseting Controller {Messenger.IpAddress}");
            AllStatTimer.Stop();
            Messenger.SendMessage(new AACommMessage($"AReset"));
            
            //TODO:Wait for controller to Reset.
        }

        /// <summary>
        /// Save will save the parameters to a non-volatile (flash) memory.
        /// After the Save command is entered, first the previous contents of the parameter area in the non-volatile memory is erased.Then, all the parameters that should be saved to flash are copied from the volatile memory to the flash.
        /// All axis should be turned off when this command is called.
        /// </summary>
        public void Save()
        {
            Messenger.SendMessage(new AACommMessage($"ASave"));
        }

        /// <summary>
        /// Starts pulling AllStat data
        /// </summary>
        public void StartAllStatTimer()
        {
            this.AllStatTimer.Interval = this.AllStatRefreshPeriod;
            this.AllStatTimer.Start();
        }

        /// <summary>
        /// Stop requesting AllStat Data
        /// </summary>
        public void StopAllStatTimer()
        {
            this.AllStatTimer.Stop();
        }


        public void ResetAxes()
        {
            foreach(Axis axis in this.AxesList)
            {
                axis.Reset();
            }
        }

        /// <summary>
        /// Disconnect from Controller
        /// </summary>
        public void Disconnect()
        {
            Messenger.Disconnect();
        }

        /// <summary>
        /// Send Data to a Register
        /// </summary>
        /// <param name="register"></param>
        /// <param name="value"></param>
        public void SetRegister<T>(string register, T value)
        {
            Messenger.SetRegister<T>(register, value);
        }

        /// <summary>
        /// Get Data from Register
        /// </summary>
        /// <param name="register"></param>
        public T GetRegister<T>(string register) => Messenger.GetRegister<T>(register);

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
