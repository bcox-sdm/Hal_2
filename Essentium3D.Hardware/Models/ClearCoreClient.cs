using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hardware.Models
{
    public class ClearCoreClient
    {
        #region Properties
        public string IpAddress { get; set; }

        public bool IsConnected => _client?.Connected ?? false;
        public int Port { get; set; }
        #endregion

        #region Private Members
        private TcpClient _client;
        private NetworkStream _stream;
        #endregion


        // Event declaration for when data is received
        public event EventHandler<string> DataReceived;

        public ClearCoreClient(string ipAddress, int port)
        {
            IpAddress = ipAddress;
            Port = port;
        }

        public void Connect()
        {
            _client = new TcpClient();
            _client.Connect(IpAddress, Port);
            _stream = _client.GetStream();
            // Start a background thread to continuously receive data
            // Set a timeout for receiving data
            _client.ReceiveTimeout = 3 * 1000;
            ThreadPool.QueueUserWorkItem(StartListening, _client);
        }

            /// <summary>
            /// Reading incoming data from ethernet server
            /// </summary>
            private async void StartListening(object clientObject)
        {
            byte[] buffer = new byte[1024];
            int bytesRead;
            if (IsConnected)
            {
                // Keep reading from the stream until it's closed
                try
                {

                    // Create new thread for every event
                    // https://www.codeproject.com/Articles/5341837/Asynchronous-Events-in-Csharp
                    await Task.Factory.StartNew(async () =>
                        {
                            StringBuilder fullMessage = new StringBuilder();
                            
                            while (true)
                            {
                                
                                bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                                string data = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);
                                int countCloseIntructions = buffer.Where(D => D == 38).Count();
                            
                                if  (bytesRead >0)
                                {
                                   fullMessage.Append(data);
                                    buffer = new byte[1024];
                                }

                                if (countCloseIntructions > 0) {
                                    
                                    
                                    string fullMessageData = fullMessage.ToString();
                                    int index = data.LastIndexOf("&");

                                    string processMessage = fullMessageData.Substring(0, index+1);

                                    fullMessage.Clear();
                                    fullMessage.Append(fullMessageData.Substring(index + 1));
                                    
                                    DataReceived?.Invoke(this, processMessage);

                                }

                                if (bytesRead == 0)
                                {
                                    throw new Exception("No message received within the timeout.");
                                }

                                await Task.Delay(50);
                                
                            }
                        }
                    );
                }
                catch
                {
                    this.Close();
                };

            }
        }

        /// <summary>
        /// Send data to the server
        /// </summary>
        /// <param name="data"></param>        
        public void Send(string data)
        {
            try
            {
                byte[] buffer = System.Text.Encoding.ASCII.GetBytes(data);
                _stream.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Close the connection
        /// </summary>
        public void Close()
        {
            _client?.Close();
        }

    }

}
