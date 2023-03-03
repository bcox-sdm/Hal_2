using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClearCoreStandAlone
{
    public class ClearCoreClient
    {
        public string IpAddress { get; set; }
        public int Port { get; set; }
        private TcpClient client;
        private NetworkStream stream;
    // Event declaration for when data is received
    public event EventHandler<string> DataReceived;
    public ClearCoreClient(string ipAddress, int port)
    {
            IpAddress = ipAddress;
            Port = port;
    }

    public void Connect()
    {
        client = new TcpClient();
        client.Connect(IpAddress, Port);
        stream = client.GetStream();
        StartListening();
    }
        private async void StartListening()
    {
        byte[] buffer = new byte[1024];
        int bytesRead;
        // Keep reading from the stream until it's closed
        while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            string data = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
            DataReceived?.Invoke(this, data);
        }
    }
    // Send data to the server
    public void Send(string data)
    {
        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(data);
        stream.Write(buffer, 0, buffer.Length);
    }

    // Close the connection
    public void Close()
    {
        client.Close();
    }
}

}
