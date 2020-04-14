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
using Essentium3D.Agito.Core.Errors;
using Essentium3D.Agito.ErrorHandler.Register;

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
                    ControllerType controllerType = (ControllerType) messenger.AACommControllerType;
                    Console.WriteLine($"Successful Connection to {messenger.IpAddress}: {System.Enum.GetName(typeof(ControllerType),controllerType)} ");
                    Task.Run(() => { GenerateAllStat(); });
                    break;
                case ConnectResult.AlreadyConnected:
                    Console.WriteLine($"ConnectResult.AlreadyConnected: { messenger.IpAddress }");
                    break;
                case ConnectResult.AACommServerNotRunning:
                case ConnectResult.InvalidControllerType:
                case ConnectResult.FailIdentity:
                case ConnectResult.FailControllerType:
                    Console.WriteLine($"ConnectResult.FailControllerType: { messenger.IpAddress }");
                    if (RestartAACommServer())
                        break;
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
                    Console.WriteLine($"{System.Enum.GetName(typeof(ConnectResult), connectResult)}: { messenger.IpAddress }");
                    throw new AgitoConnectionException(connectResult);
                default:
                    Console.WriteLine($"Connection to  {messenger.IpAddress} does not work correctly, ({connectResult.ToString()})");
                    throw new AgitoConnectionException(connectResult);
            }
        }

        /// <summary>
        /// Routine to close and open AACommServer
        /// </summary>
        /// <returns></returns>
        public bool RestartAACommServer()
        {
            Console.WriteLine($"Attempting reconnection by restarting AACommServer");
            Console.WriteLine($"Restarting AACommServer...");
            if(messenger.IsServerRunning) 
                CloserServer();
            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => !messenger.IsServerRunning,
                TimeSpan.FromSeconds(10)))
            {
                StartServer("");
                if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => messenger.IsServerRunning,
                    TimeSpan.FromSeconds(10)))
                {
                    Connect();
                    return true;
                }
            }
            return false;
        }

        public void DefragmentAllStat()
        {
            FieldInfo[] allStatFields = AllStat.GetType().GetFields();

            foreach (Axis axis in AxesList)
            {
                var allStatAxisData = allStatFields.FirstOrDefault(data => data.Name.ToString() == axis.Port.ToString());
                AllStatDataToAxis((AllStatAxisData)allStatAxisData.GetValue(AllStat), axis);
            }
        }

        private void AllStatDataToAxis(AllStatAxisData data, Axis axis)
        {
            CNC.FreeSpace = Convert.ToInt32(data.CNCAStatus_7);
            
            if (axis != null)
            {
                axis.Motor = (ON_OFF)data.MotorOn;
                axis.Position = data.Pos;
                axis.MotionStat = (MotionStat)data.MotionStat;
                axis.HomingStat = (HomingStat)data.HomingStat;
                axis.MotionReason = (MotionReason)data.MotionReason;
                var cncMotionStatus = data.CNCAStatus_10 ;
                cncMotionStatus &= 0x1;
                axis.CNCMotionStat = (CNCMotionStat)cncMotionStatus;
                //axis.MotorFault =  new MotorFault(data.ConFlt);
                //axis.Faults(data.ConFlt);
            }
        }

        public void ResetAxes()
        {
            throw new NotImplementedException();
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

            messenger.SendMessage(OnSendRegisterIsCalled, register, MessageType.Regular);
            _sendRegisterInProgress = true;
            do
            {
            } while (_sendRegisterInProgress);
        }

        public void SendRegister(Action<object, AACommEventArgs> functionToDo, string register)
        {

            messenger.SendMessage(functionToDo + OnSendRegisterIsCalled, register, MessageType.Regular);
            _sendRegisterInProgress = true;
            do
            {

            } while (_sendRegisterInProgress);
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
                int mask = 0x1 << ((int)axis.Id - 'A');
                axesMask |= mask;
            }
            return axesMask;
        }

        public string GetRegisterCodeByName(string registerName)
        {
            var register = RegistersList.Where(x => x.Name == registerName).FirstOrDefault();
            if (register == null)
               throw new RegisterException(REGISTER_ERRORS.NOT_FOUND);
            return register.ToString();
        }
    }
}
