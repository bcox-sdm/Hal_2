using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;
using Essentium3D.Support.Models;

namespace Essentium3D.Hardware.Models
{
    public class ClearCore
    {
        public event EventHandler<string> MessageReceived;
        IPAddress _ipAddress;
        IPAddress _hostIPAddress;
        int _sendMessagePort;
        int _listenMessagePort;

        private IPEndPoint _remoteEndPoint;
        private Socket _server;
        public ClearCore(string clearCoreAddress, int sendMessagePort, string hostIPAddress, int listenMessagePort)
        {
            _ipAddress = IPAddress.Parse(clearCoreAddress);
            _sendMessagePort = sendMessagePort;
            _hostIPAddress = IPAddress.Parse(hostIPAddress);
            _listenMessagePort = listenMessagePort;
            _remoteEndPoint = new IPEndPoint(_ipAddress, _sendMessagePort);
            _server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        }

        public void SendMessage(string msg)
        {
            // Send command to load filament to clearcore. 
            byte[] data = Encoding.ASCII.GetBytes(msg);
            _server.SendTo(data, data.Length, SocketFlags.None, _remoteEndPoint);
        }
        object _lock = new object();
        private void StartListening(Action<string> doTask)
        {
            IPEndPoint ServerEndPoint = new IPEndPoint(_hostIPAddress, _listenMessagePort); //IPAddress.Any
            Socket WinSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            WinSocket.Bind(ServerEndPoint);
            // Change to Thread
            var task = new Task(() =>
            {
                while (true)
                {

                    byte[] listenerData = new byte[50];
                    string clearCoreMessage;
                    //Console.Write("Waiting for client");
                    IPEndPoint sender1 = new IPEndPoint(IPAddress.Any, 0);
                    EndPoint Remote = sender1;
                    int recv = WinSocket.ReceiveFrom(listenerData, ref Remote);

                    //Console.WriteLine("Message received from {0}:", Remote.ToString());
                    clearCoreMessage = Encoding.ASCII.GetString(listenerData, 0, recv);

                    lock (_lock)
                    {
                        doTask(clearCoreMessage);
                    }
                }
            });
            task.Start();
        }

        /// <summary>
        /// Trigger Critical Event
        /// </summary>
        /// <param name="error"></param>
        public virtual void OnMessageReceived(string args)
        {
            MessageReceived?.Invoke(this, args);
        }





    }
}

