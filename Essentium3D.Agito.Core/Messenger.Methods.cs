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
using Essentium3D.Agito.Core.Keywords;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        /// <summary>
        /// Starts connection to Agito controller based on IP address and controller type 
        /// </summary>
        /// <param name="forceAboutData"></param>
        /// <returns></returns>
        public ConnectResult Connect(bool forceAboutData)
        {
            var _segments = IpAddress.Split('.').ToList();
            return CommAPI.Connect(new ConnectionData
            {
                ControllerType = (int)AACommControllerType,
                CommChannelType = ChannelType.Ethernet,
                ET_IP_1 = Convert.ToInt32(_segments.ElementAt(0)),
                ET_IP_2 = Convert.ToInt32(_segments.ElementAt(1)),
                ET_IP_3 = Convert.ToInt32(_segments.ElementAt(2)),
                ET_IP_4 = Convert.ToInt32(_segments.ElementAt(3)),
                Name = IpAddress
            }, forceAboutData);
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
                return false;
            //Helper class to check limits
            KeywordParameter<T> keyword = new KeywordParameter<T>(CommAPI.MessagesContainer.GetDataFromMnemonic(param));
            AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic} = ");
            AACommEventArgs result = SendMessage(message);
            if (result.IsError)
                return false;
            return true;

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
                return default;
            //Helper class to check limits and convert values to desired units
            KeywordParameter<T> keyword = new KeywordParameter<T>(CommAPI.MessagesContainer.GetDataFromMnemonic(param));
            AACommMessage message = new AACommMessage($"{portId}{keyword.InfoData.Mnemonic}");
            AACommEventArgs result = SendMessage(message);
            return keyword.GetValueFromResponse(result);
        }

        /// <summary>
        /// Starts AACommServer
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string StartServer(string path) => CommAPI.StartAACommServer(path);

        /// <summary>
        /// Disconnects Controller
        /// </summary>
        public void Disconnect() => CommAPI.Disconnect();

        /// <summary>
        /// Close AAComm Server
        /// </summary>
        public void CloserServer() => CommAPI.CloseAACommServer();

        #region AAcomm Server Methods
        /// <summary>
        /// Routine to close and open AACommServer
        /// </summary>
        /// <returns></returns>
        public bool RestartAACommServer()
        {
            Logger.WriteLine($"Attempting reconnection by restarting AACommServer");
            Logger.WriteLine($"Restarting AACommServer...");
            if (IsServerRunning)
                CloserServer();
            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => !IsServerRunning,
                TimeSpan.FromSeconds(10)))
            {
                StartServer(path:"");
                if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => IsServerRunning,
                    TimeSpan.FromSeconds(10)))
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

    }
}
