using AAComm;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        private bool _allStatConnectError = false;
        /// <summary>
        /// Delegate to switch between Async and sync calls
        /// </summary>
        /// <param name="message"></param>
        public delegate AACommEventArgs SendMessageDelegate (AACommMessage message);

        /// <summary>
        /// Delegate function that could be Async or sync depending of the property SyncMode
        /// </summary>
        public SendMessageDelegate SendMessage;

        internal void ResetLatchedErrors()
        {
            _allStatConnectError = false;
        }

        /// <summary>
        /// Asynchronous message to Agito Controller
        /// </summary>
        /// <param name="aaCommMessage"></param>
        /// <returns></returns>
        private AACommEventArgs AsyncSendMessage(AACommMessage aaCommMessage)
        {
            if (this.MessageMode == SyncMode.SYNC)
                throw new AgitoException(AgitoWrapperErrorCodes.ASYNC_ILEGAL,$"Ilegal Async Message Request, Message is in SYNC mode");
            //Subscribe to ErrorHandler
            if (aaCommMessage.OnReplyReceived != null)
            {
                EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(aaCommMessage.OnReplyReceived);
                eventHandler += ErrorHandlerCallBack;
                aaCommMessage = new AACommMessage(eventHandler, aaCommMessage.Message, aaCommMessage.MessageType, aaCommMessage.TimeoutMs);
            }
            else
            {
                aaCommMessage = new AACommMessage(ErrorHandlerCallBack, aaCommMessage.Message, aaCommMessage.MessageType, aaCommMessage.TimeoutMs);
            }

            CommAPI.Send(aaCommMessage);

            return new AACommEventArgs(aaCommMessage.Message,"ASYNC MODE subscribe to OnReplyReceived");
        }

        internal void SetParameter<T>(string v, object p, char portIdChar)
        {
            throw new NotImplementedException();
        }

        private readonly object lockMe = new object();

        /// <summary>
        /// Synchronous message to Agito Controller
        /// </summary>
        /// <param name="aaCommMessage"></param>
        /// <returns></returns>
        private AACommEventArgs SyncSendMessage(AACommMessage aaCommMessage)
        {
            // JJF -- There is a multithreading issue here. 

            lock(lockMe)
            {
                if (this.MessageMode == SyncMode.ASYNC)
                    throw new AgitoException(AgitoWrapperErrorCodes.SYNC_ILEGAL, $"Ilegal Sync Message Request, Message is in ASYNC mode");
                AACommEventArgs response = CommAPI.SendReceive(aaCommMessage);
                return CheckResponseError(response);
            }
        }

        /// <summary>
        /// This function checks if the response is error or is boot and triggers the OnMessageErrorEvent with the corresponding message
        /// </summary>
        /// <param name="response"></param>
        private AACommEventArgs CheckResponseError(AACommEventArgs response)
        {
            if (response.IsBoot)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.IS_BOOT_MODE, $"Controller is BOOT mode, Please Contact Service");
                //OnMessageErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.IS_BOOT_MODE, $"Controller is BOOT mode, Please Contact Service"));
            }
            if (response.IsError | response.MsgReceived.Contains("ERR"))
            {
                string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(response, CommAPI.MessagesContainer);
                if (error.Contains("Not Connected!") || error.Contains("FATAL: Timeout"))
                {
                    DisconnectUnlock = false; // lock
                    bool successfulReconnect = false;
                    for (int i = 0; i < 10; i++)
                    {
                        Logger.WriteLine($"Reconnection Attempt {i + 1}");
                        successfulReconnect = Connect();
                        if (successfulReconnect)
                        {
                            Logger.WriteLine("Reconnection Successful");
                            DisconnectUnlock = true; // unlock
                            return RetrySendReceive(response);
                        }

                        // Try to ping the controller to see if it's up.
                        using (Ping ping = new Ping())
                        {
                            try
                            {
                                string remoteIp = this.IpAddress;
                                int timeoutMillis = 1000;

                                PingReply reply = ping.Send(remoteIp, timeoutMillis);
                                if (reply != null && reply.Status == IPStatus.Success)
                                {
                                    Logger.WriteLine($"ICMP ping to {reply.Address} succeeded. Roundtrip {reply.RoundtripTime} ms");
                                }
                                else
                                {
                                    Logger.WriteLine($"ICMP ping to {reply.Address} failed. Check network connection.");
                                }
                            }
                            catch (PingException)
                            {
                                Logger.WriteLine($"ICMP ping threw an exception.");
                            }
                        }

                        Thread.Sleep(10 * i);
                    }
                    DisconnectUnlock = true; // unlock

                    if (!successfulReconnect)
                    {
                        Logger.WriteLine("Reconnection Failed");
                        if (response.MsgSent.Contains("AllStat"))
                        {
                            if (_allStatConnectError)
                                return response;
                            _allStatConnectError = true;

                        }

                        IsConnected = false;

                        //OnConnectionErrorEvent(new AgitoWrapperEventArgs(AgitoWrapperErrorCodes.NOT_CONNECTED, error));
                        throw new AgitoException(AgitoWrapperErrorCodes.NOT_CONNECTED, error);
                    }
                }
                
                if (error.Contains("requires array index") || error.Contains("Unknown controller error code") || error.Contains("The number of received bytes is unexpected"))
                {
                    return RetrySendReceive(response);
                }
                OnMessageErrorEvent(error);
            }
            _retryCounter = 0;
            return response;
        }

        private int _retryCounter = 0;
        private const int MAX_RETRIES = 3;

        private AACommEventArgs RetrySendReceive(AACommEventArgs retryResponse)
        {
            if (_retryCounter < MAX_RETRIES)
            {
                _retryCounter++;
                Logger.WriteLine($"Retry No. {_retryCounter}, Msg{retryResponse.MsgSent}");
                AACommEventArgs response = CommAPI.SendReceive(new AACommMessage(retryResponse.MsgSent));
                return CheckResponseError(response);
            }
            else 
            {
                string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(retryResponse, CommAPI.MessagesContainer);
                _retryCounter = 0;
                throw new AgitoException(AgitoWrapperErrorCodes.RETRY_ERROR, error);
            }
        }
    }
}
