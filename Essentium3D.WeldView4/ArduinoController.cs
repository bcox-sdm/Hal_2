using Common;
using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DeviceArduino
{
    public class ArduinoController
    {
        private SerialPort _serialPort; // COM port object

        public bool IsConnected => (_serialPort == null ? false : _serialPort.IsOpen);

        // Connects to the camera trigger controller (arduino or other)
        public void Connect()
        {
            // Search through all existing ports
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                try
                {
                    Console.Write($"Looking for trigger controller on {port}...");
                    _serialPort = new SerialPort(port)
                    {
                        BaudRate = 9600,  // Set baud rate to match the device
                        Parity = Parity.None,
                        StopBits = StopBits.One,
                        DataBits = 8,
                        RtsEnable = true,
                        DtrEnable = true,
                        ReadTimeout = 500,
                        WriteTimeout = 500,
                    };

                    //_serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

                    // Send a string that should cause the controller to identify itself
                    _serialPort.Open();

                    //if( _serialPort.IsOpen ) { Console.WriteLine("Serial port is opened."); }

                    _serialPort.WriteLine("IDENTIFY");

                    // Read the response
                    string response = _serialPort.ReadLine();

                    // Check the response for the correct identification string
                    if (response.Trim() == "XirisTriggerController")
                    {
                        // The correct device has been found.
                        Console.WriteLine("Found.");
                        return;
                    }
                    else
                    {
                        // Not the right device. Close the connection.
                        Console.WriteLine("FAILED.");
                        _serialPort.Close();
                        _serialPort = null;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception if needed, for example log it or show a message to the user
                    var s = $"Error while connecting to the trigger controller {port}: {ex.Message}";
                    Logger.WriteError(s);
                    Console.WriteLine(s);

                    if (_serialPort != null)
                    {
                        _serialPort.Close();
                        _serialPort = null;
                    }
                }
            }

            // Device search was unsuccessful
            if (_serialPort == null)
            {
                // Could not establish connection to the Arduino
                Console.WriteLine("Trigger controller connection failed.");
            }
        }

        // Closes the serial port
        public void Disconnect()
        {
            if (_serialPort != null)
            {
                if (_serialPort.IsOpen) 
                { 
                    _serialPort.Close(); 
                }
            }
        }

        // Sets the pulse frequency
        public async Task SetFrequency(int frequency)
        {
            if (frequency <= 0)
            {
                Console.WriteLine("Frequency must be greater than 1 Hz.");
                return;
            }

            string response = await SendCommand("SET FREQUENCY " + frequency);

            if (response != frequency.ToString())
            {
                Console.WriteLine("Failed to set frequency.");
            }
        }

        // Getter to return the current pulse frequency of the MCU
        public async Task<int> GetFrequency()
        {
            string response = await SendCommand("GET FREQUENCY");
            return int.Parse(response);
        }

        public async Task StartTrigger()
        {
            string response = await SendCommand("START");
            if (response != "START")
            {
                Console.WriteLine("Failed to start trigger.");
            }
        }

        // Stop all frequency triggering
        public async Task StopTrigger()
        {
            string response = await SendCommand("STOP");
            if (response != "STOP")
            {
                Console.WriteLine("Failed to stop trigger.");
            }
        }

        // Send one and only one trigger pulse
        public async Task SingleTrigger()
        {
            string response = await SendCommand("SINGLE");
            if (response != "SINGLE")
            {
                Console.WriteLine("Failed to send a single trigger.");
            }
        }

        // Async sending of commands
        private async Task<string> SendCommand(string command)
        {
            try
            {
                Console.WriteLine("Sending " + command + " to trigger controller.");
                _serialPort.WriteLine(command);
                string response = await ReadLineAsync(_serialPort);
                Console.WriteLine("Trigger controller response: " + response);
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Trigger controller serial timeout: " + ex.Message);
                return "";
            }
        }

        // Since the built-in C# serial library is not great with async, we implement a bit more here.
        private async Task<string> ReadLineAsync(SerialPort serialPort, CancellationToken ct = default)
        {
            var data = new StringBuilder();
            while (true)
            {
                ct.ThrowIfCancellationRequested();

                await Task.Delay(50); // Wait and let other code run

                if (serialPort.BytesToRead > 0)
                {
                    string newData = serialPort.ReadExisting();
                    var lines = newData.Split('\n');

                    // If we only received a partial line, append it to the data and wait for more.
                    if (lines.Length == 1)
                    {
                        data.Append(lines[0]);
                    }
                    else
                    {
                        // Otherwise, append the first part to data and return it, and leave the remainder for the next read.
                        data.Append(lines[0]);
                        return data.ToString().Trim('\r');
                    }
                }
            }
        }
    }
}