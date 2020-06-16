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



        private void CreateCNC()
        {
            CNC = new CNC(Messenger);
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

        #region AllStat Methods

        /// <summary>
        /// Request AllStat to Agito controller 
        /// </summary>
        public void RequestAllStat()
        {
            AACommEventArgs response = Messenger.SendMessage(new AACommMessage(OnAllstatIsCalled, $"AAllStat[{GetAxesMask()}],{(int)GroupMask.All}",MessageType.About));
            if(Messenger.MessageMode == SyncMode.SYNC)
            {
                // TODO AIdentity[25] gives the 127 hardcode 
                AllStat = new AllStatInterpreter(127)
                .ParseAllStatData(GetAxesMask(),
                    Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);

                DefragmentAllStat();
                // TODO: check Axis Limits
                // TODO: Sensors and periferals
            }
        }

        /// <summary>
        /// Extract AllStat data
        /// </summary>
        public void DefragmentAllStat()
        {
            FieldInfo[] allStatFields = AllStat.GetType().GetFields();

            foreach (Axis axis in AxesList)
            {
                var allStatAxisData = allStatFields.FirstOrDefault(data => data.Name.ToString() == axis.PortId.ToString());
                ExtractAxisDataFromAllStat((AllStatAxisData)allStatAxisData.GetValue(AllStat), axis);
            }

            //TODO: Get Controller Data
            //TODO: Error Management
        }

        /// <summary>
        /// Extract Allstat data from requested <paramref name="axis"/>
        /// </summary>
        /// <param name="allStatdata"></param>
        /// <param name="axis"></param>
        private void ExtractAxisDataFromAllStat(AllStatAxisData allStatdata, Axis axis)
        {
            CNC.FreeSpace = Convert.ToInt32(allStatdata.CNCAStatus_7);

            if (axis != null)
            {
                axis.Motor = (ON_OFF)allStatdata.MotorOn;
                axis.Position = allStatdata.Pos;
                axis.MotionStat = (MotionStat)allStatdata.MotionStat;
                axis.HomingStat = (HomingStat)allStatdata.HomingStat;
                axis.MotionReason = (MotionReason)allStatdata.MotionReason;
                var cncMotionStatus = allStatdata.CNCAStatus_10;
                cncMotionStatus &= 0x1;
                axis.CNCMotionStat = (CNCMotionStat)cncMotionStatus;
                //axis.MotorFault =  new MotorFault(data.ConFlt);
                //axis.Faults(data.ConFlt);
            }
        }

        /// <summary>
        /// Function used on AllStat. Calculates the mask that represent the connected axes.
        /// </summary>
        /// <returns></returns>
        private int GetAxesMask()
        {
            int axesMask = 0;
            foreach (Axis axis in AxesList)
            {
                int mask = 0x1 << (int)(axis.PortId - PortId.A);
                axesMask |= mask;
            }
            return axesMask;
        }
        #endregion
    }
}
