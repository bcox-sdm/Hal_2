using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.Domain.Keywords;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Agito.Domain.Corner;
using System.Net.Configuration;
using AAComm.Extensions;
using Essentium3D.Agito.Domain;
using System.IO;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        /// <summary>
        /// Starts connection to Agito controller based on IP address and controller type. Returns true if succesful
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            List<string> _segments = IpAddress.Split('.').ToList();
            ConnectionData connectionData = new ConnectionData
            {
                ControllerType = (int)AACommControllerType,
                CommChannelType = ChannelType.Ethernet,
                ET_IP_1 = Convert.ToInt32(_segments.ElementAt(0)),
                ET_IP_2 = Convert.ToInt32(_segments.ElementAt(1)),
                ET_IP_3 = Convert.ToInt32(_segments.ElementAt(2)),
                ET_IP_4 = Convert.ToInt32(_segments.ElementAt(3)),
                Name = IpAddress
            };
            if (!IsServerRunning) 
            {
                var files = Directory.GetFiles(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), "AACommServer.exe");
                StartServer(files[0]);
            }
            ConnectResult connectResult = _commAPI.Connect(connectionData);

            switch (connectResult)
            {
                case ConnectResult.Success:
                    ControllerType controllerType = (ControllerType)AACommControllerType;
                    Logger.WriteLine($"Successful Connection to {IpAddress}: {System.Enum.GetName(typeof(ControllerType), controllerType)} ");
                    break;
                case ConnectResult.AlreadyConnected:
                    Logger.WriteLine($"ConnectResult.AlreadyConnected: { IpAddress }");
                    break;
                case ConnectResult.AACommServerNotRunning:
                case ConnectResult.InvalidControllerType:
                case ConnectResult.FailIdentity:
                case ConnectResult.FailControllerType:
                    Logger.WriteLine($"ConnectResult.FailControllerType: { IpAddress }");
                    Logger.WriteLine($"Attempting to reconnect AACommServer...");
                    if (RestartAACommServer())
                    {
                        Logger.WriteLine("AACommServer Restarted Succesfully");
                        connectResult = _commAPI.Connect(connectionData);
                        if (connectResult == ConnectResult.Success)
                        {
                            controllerType = (ControllerType)AACommControllerType;
                            Logger.WriteLine($"Successful Connection to {IpAddress}: {System.Enum.GetName(typeof(ControllerType), controllerType)} ");
                            break;
                        }
                        else
                            Logger.WriteLine($"Connection to {IpAddress} failed on Second Attempt, ({connectResult.ToString()})");
                    }
                    else
                        Logger.WriteLine("Failed to Restart Server");
                    //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.CONNECTION_ERROR, $"{this}: {connectResult.ToString()}"));
                    IsConnected = false;
                    return false;

                case ConnectResult.FailAboutData:
                case ConnectResult.CorruptAboutFile:
                    Logger.WriteLine($"{System.Enum.GetName(typeof(ConnectResult), connectResult)}: { IpAddress }");
                    Logger.WriteLine("Forcing About Data...");
                    connectResult = _commAPI.Connect(connectionData, true);
                    if (connectResult == ConnectResult.Success)
                    {
                        controllerType = (ControllerType)AACommControllerType;
                        Logger.WriteLine($"Successful Connection to {IpAddress}: {System.Enum.GetName(typeof(ControllerType), controllerType)} ");
                        break;
                    }
                    else
                        Logger.WriteLine($"Connection to {IpAddress} failed on Second Attempt, ({connectResult.ToString()})");
                    IsConnected = false;
                    return false;
                case ConnectResult.FailControllerInBootMode:
                case ConnectResult.InvalidConnectionData:
                case ConnectResult.RequiredConnectionUnavailable:
                case ConnectResult.FailIOOperation:
                case ConnectResult.FailOpenCommHandler:
                case ConnectResult.FailRS232ClearBuffer:
                case ConnectResult.FailRS232CableType:
                case ConnectResult.FailCANDelay:
                case ConnectResult.CANLibMissing:
                    Logger.WriteLine($"{System.Enum.GetName(typeof(ConnectResult), connectResult)}: { IpAddress }");
                    //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.CONNECTION_ERROR, $"{this}: {connectResult.ToString()}"));
                    IsConnected = false;
                    return false;
                default:
                    IsConnected = false;
                    //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.CONNECTION_ERROR, $"{this}: {connectResult.ToString()}"));
                    return false;
            }
            IsConnected = true;
            return true;
        }

        /// <summary>
        /// Disconnects Controller
        /// </summary>
        public void Disconnect()
        {
            IsConnected = false;
            CommAPI.Disconnect();
        }

        /// <summary>
        /// Returns true if set value is succesful
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="value"></param>
        /// <param name="portId"> Optional </param>
        public bool SetParameter<T>(string param, T value, char portId = 'A')
        {
            if (!IsConnected)
            {
                string msg = $"SetParameters: {portId}{param} = {value}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
            }
            try
            {
                //Helper class to check limits
                string[] parameters = param.Split('[');
                MessageData infoData = CommAPI.MessagesContainer.GetDataFromMnemonic(parameters[0]);
                Keyword<T> keyword = new Keyword<T>(infoData);
                string index = parameters.Length > 1 ? "[" + parameters[1] : "";
                AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic}{index} = {keyword.SetValueForMessage(value)}");
                AACommEventArgs result = SendMessage(message);
                if (result.IsError)  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GET_REGISTER, ex);
                //OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));=
                return false;
            }
        }

        /// <summary>
        /// Helper function used to request parameters from Axis or controllers. Do not use for isCommand type keywords.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="portId"></param>
        /// <returns></returns>
        public T GetParameter<T>(string param, char portId = 'A')
        {
            if (!IsConnected)
            {
                string msg = $"GetParameters: {portId}{param}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            //Helper class to check limits and convert values to desired units
            try
            {
                string[] parameters = param.Split('[');
                MessageData infoData = CommAPI.MessagesContainer.GetDataFromMnemonic(parameters[0]);
                Keyword<T> keyword = new Keyword<T>(infoData);
                string index = parameters.Length > 1 ? "[" + parameters[1] : "";
                AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic}{index}");

                //Prepare and Send Message
                AACommEventArgs result = SendMessage(message);
                if (result.IsError)  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                    return default;
                return Keyword<T>.GetValueFromResponse(result);
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GET_CAN_CODE, ex);
                //OnMessageErrorEventOnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.GET_PARAMETER, ex.ToString()));
                return default;
            }
        }

        /// <summary>
        /// Returns true if send command is succesful
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="command"></param>
        /// <param name="argument"> Some Commands need an argument</param>
        /// <param name="portId"></param>
        public bool SendCommand(string command, char portId = 'A')
        {
            if (!IsConnected)
            {
                string msg = $"SendCommand: {portId}{command}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
            }
            try
            {
                //Helper class to check limits and convert values to desired units

                string[] parameters = command.Split('[');
                MessageData infoData = CommAPI.MessagesContainer.GetDataFromMnemonic(parameters[0]);
                Keyword<int> keyword = new Keyword<int>(infoData);
                string index = parameters.Length > 1 ? "[" + parameters[1] : "";
                AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic}{index}");

                //Keyword<int> keyword = new Keyword<int>(CommAPI.MessagesContainer.GetDataFromMnemonic(command));

                //Prepare and Send Message
                //AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic}");
                AACommEventArgs result = SendMessage(message);
                if (result.IsError)  
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.SEND_COMMAND, ex);
                //OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SEND_COMMAND, ex.ToString()));
            }
        }

        /// <summary>
        /// Returns true if set register is succesful
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="register"></param>
        /// <param name="value"></param>
        public bool SetRegister<T>(string register, T value)
        {
            if (!IsConnected)
            {
                string msg = $"SetRegister: {register} = {value}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            try
            {
                //Prepare and Send Message
                AACommMessage message = new AACommMessage($"{register} = {Convert.ToInt32(value)}");
                AACommEventArgs result = SendMessage(message);
                if (result.IsError)  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GET_REGISTER, ex);
                // OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));
                return false;
            }
        }

        /// <summary>
        /// Helper method to catch errors when sending a segment in parts using string list
        /// </summary>
        /// <param name="segmentParts"></param>
        /// <returns></returns>
        public bool SendSegmentParts(List<string> segmentParts)
        {
            if (!IsConnected)
            {
                string msg = $"Send Segment Type: {segmentParts.First()}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            try
            {
                //Prepare and Send Message
                foreach (string part in segmentParts)
                {
                    AACommMessage message = new AACommMessage(part, MessageType.Regular, AAComm.Shared.TimeoutMs.Default);
                    AACommEventArgs result = SendMessage(message);
                    if (result.IsError | result.MsgReceived.Contains("ERR"))  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                    {
                        //string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(result, CommAPI.MessagesContainer);
                        //Logger.WriteLine($"ERROR: {error}");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.SEND_SEGMENT_PART_ERROR, ex);
                // OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));
                return false;
            }
        }

        /// <summary>
        /// Helper method to catch errors when sending segments in BMC mode
        /// </summary>
        /// <param name="bulkMessage"></param>
        /// <returns></returns>
        public  bool SendSegments(string bulkMessage)
        {
            if (!IsConnected)
            {
                string msg = $"Send Bulk Message starting with: {bulkMessage.Split(',')[0]}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            try
            {
                //Prepare and Send Message
                AACommMessage message = new AACommMessage(bulkMessage,MessageType.BulkMessageCNC, AAComm.Shared.TimeoutMs.Default);
                AACommEventArgs result = SendMessage(message);
                if (result.IsError | result.MsgReceived.Contains("ERR"))  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                {
                    //string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(result, CommAPI.MessagesContainer);
                    //Logger.WriteLine($"ERROR: {error}");
                    return false;
                }
                    
                return true;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.SEND_SEGMENTS_ERROR, ex);
                // OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));
                return false;
            }
        }

        /// <summary>
        /// Helper method to catch errors when sending Bulk Message
        /// </summary>
        /// <param name="bulkMessage"></param>
        /// <returns></returns>
        public string SendBulkMessage(string bulkMessage)
        {
            if (!IsConnected)
            {
                string msg = $"Send Bulk Message starting with: {bulkMessage.Split(',')[0]}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            try
            {
                //Prepare and Send Message
                AACommMessage message = new AACommMessage(bulkMessage, MessageType.BulkMessage, AAComm.Shared.TimeoutMs.Default);
                AACommEventArgs result = SendMessage(message);
                if (result.IsError | result.MsgReceived.Contains("ERR"))  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                {
                    //string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(result, CommAPI.MessagesContainer);
                    //Logger.WriteLine($"ERROR: {error}");
                    return "";
                }

                return result.MsgReceived;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.SEND_SEGMENTS_ERROR, ex);
                // OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));
                return "";
            }
        }

        /// <summary>
        /// Helper function used to request register data
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="register"></param>
        /// <returns></returns>
        public T GetRegister<T>(string register)
        {
            if (!IsConnected)
            {
                string msg = $"GetRegister: {register}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return default;
            }
            //Helper class to check limits and convert values to desired units
            try
            {
                AACommMessage message = new AACommMessage($"{register}");

                //Prepare and Send Message
                AACommEventArgs result = SendMessage(message);
                if (result.IsError)  //OnMessageErrorEvent is triggered on Send Message no need to handle here
                    return default;
                return Keyword<T>.GetValueFromResponse(result);
            }
            catch(Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GET_REGISTER, ex);
                //OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.GET_PARAMETER, ex.ToString()));
                return default;
            }
        }

        /// <summary>
        /// Returns ComplexCAN Message
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public int GetCANCode(string param)
        {
            if (!IsConnected)
            {
                string msg = $"GetCanCode: {param}";
                //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, msg));
                throw new AgitoException(AgitoWrapperErrorCodes.CONNECTION_ERROR, msg);
                return 0;
            }
            try
            {
                //Helper class to check limits
                string[] parameters = param.Split('[');
                MessageData infoData = CommAPI.MessagesContainer.GetDataFromMnemonic(parameters[0]);
                string index = parameters.Length > 1 ? "[" + parameters[1] : "";
                return infoData.CANCode;
            }
            catch (Exception ex)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GET_CAN_CODE, ex);
                //OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.SET_REGISTER, ex.ToString()));=
                return 0;
            }
        }

        public void LoadUserProgram(string upPath, Action<int> onProgress = null, Action<string> onEnd = null)
        {
            AACommDownloadUP upLoader = new AACommDownloadUP
            {
                OnProgress = onProgress ?? delegate(int p) { Console.WriteLine($"UP Download Progress: {p}%"); }
            };


            if (onEnd != null)
            {
                upLoader.OnProcessEnded = onEnd;
            }

            upLoader.DownloadUserProgram(CommAPI, upPath);
        }

        #region AAcomm Server Methods

        /// <summary>
        /// Close AAComm Server
        /// </summary>
        public void CloserServer() => CommAPI.CloseAACommServer();

        /// <summary>
        /// Starts AACommServer
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string StartServer(string path) => CommAPI.StartAACommServer(path);

        /// <summary>
        /// Routine to close and open AACommServer
        /// </summary>
        /// <returns></returns>
        public bool RestartAACommServer()
        {
            Logger.WriteLine($"Attempting reconnection by restarting AACommServer");
            Logger.WriteLine($"Restarting AACommServer...");

            CloserServer();

            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => !IsServerRunning, TimeSpan.FromSeconds(10)))
            {
                StartServer(path: "");

                if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => IsServerRunning, TimeSpan.FromSeconds(10)))
                {
                    return true;
                }
            }

            return false;
        }

        #endregion
    }
}
