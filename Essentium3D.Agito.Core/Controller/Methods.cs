using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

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
                        GenerateAllStat();
                        //CreateCNC();
                    });

                    break;
                case ConnectResult.AlreadyConnected:
                    Console.WriteLine($"ConnectResult.AlreadyConnected: { messenger.IpAddress }");
                    break;
                case ConnectResult.AACommServerNotRunning:
                    Console.WriteLine("AAComm Server Not Running");
                    StartServer("");
                    Connect();
                    break;
                case ConnectResult.CorruptAboutFile:
                    Console.WriteLine($"ConnectResult.CorruptAboutFile: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.InvalidConnectionData:
                    Console.WriteLine($"ConnectResult.InvalidConnectionData: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.RequiredConnectionUnavailable:
                    Console.WriteLine($"ConnectResult.RequiredConnectionUnavailable: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailIOOperation:
                    Console.WriteLine($"ConnectResult.FailIOOperation: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                //case ConnectResult.FailOpenSocket:
                //    Console.WriteLine($"ConnectResult.FailOpenSocket: { messenger.IpAddress }");
                //    // TODO: create logic to handle this
                //    throw new AAConnectionException(connectResult);
                case ConnectResult.FailOpenCommHandler:
                    Console.WriteLine($"ConnectResult.FailOpenCommHandler: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailRS232ClearBuffer:
                    Console.WriteLine($"ConnectResult.FailRS232ClearBuffer: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailControllerInBootMode:
                    Console.WriteLine($"ConnectResult.FailControllerInBootMode: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailControllerType:
                    Console.WriteLine($"ConnectResult.FailControllerType: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailRS232CableType:
                    Console.WriteLine($"ConnectResult.FailRS232CableType: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailCANDelay:
                    Console.WriteLine($"ConnectResult.FailCANDelay: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailIdentity:
                    Console.WriteLine($"ConnectResult.FailIdentity: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.FailAboutData:
                    Console.WriteLine($"ConnectResult.FailAboutData: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.InvalidControllerType:
                    Console.WriteLine($"ConnectResult.InvalidControllerType: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                case ConnectResult.CANLibMissing:
                    Console.WriteLine($"ConnectResult.CANLibMissing: { messenger.IpAddress }");
                    // TODO: create logic to handle this
                    throw new AAConnectionException(connectResult);
                default:
                    Console.WriteLine($"Connection to  {messenger.IpAddress} does not work correctly, ({connectResult.ToString()})");
                    throw new AAConnectionException(connectResult);
            }
        }
        private void DefragmentAllStat()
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
            if (CNC.FreeSpace < Convert.ToInt32(data.CNCAStatus_7))
                CNC.FreeSpace = Convert.ToInt32(data.CNCAStatus_7);


            if (axis != null)
            {
                axis.Motor = (OnOff)data.MotorOn;
                axis.Position = data.Pos;
                axis.MotionStat = (MotionStat)data.MotionStat;
                axis.HomingStat = (HomingStat)data.HomingStat;
                axis.MotionReason = (MotionReason)data.MotionReason;
                var cncMotionStatus = data.CNCAStatus_10;
                cncMotionStatus &= 0x1;
                axis.CNCMotionStat = (CNCMotionStat)cncMotionStatus; 
                
                axis.Faults(data.ConFlt);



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
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            do
            {


            } while (_sendRegisterInProgress);
            stopWatch.Stop();
            TimeSpan ts = stopWatch.Elapsed;

            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds,
                ts.Milliseconds / 10);
            Console.WriteLine("SendRegister with RunTime: " + elapsedTime);
        }

        public void SendRegister(Action<object, AACommEventArgs> functionToDo, string register)
        {

            messenger.SendMessage(functionToDo + OnSendRegisterIsCalled, register, MessageType.Regular);
            _sendRegisterInProgress = true;
            do
            {

            } while (_sendRegisterInProgress);
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            do
            {


            } while (_sendRegisterInProgress);
            stopWatch.Stop();
            TimeSpan ts = stopWatch.Elapsed;

            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds,
                ts.Milliseconds / 10);
            Console.WriteLine("SendRegister with RunTime: " + elapsedTime);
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
                return "";
            return $"{register.ControllerPort}{register.Code}";
        }
    }
}
