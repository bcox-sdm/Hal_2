using System;
using System.IO.Ports;
using System.Threading;
using Common;
using Essentium3D.Hardware.Enums;

namespace Essentium3D.Hardware
{
    /// <summary>
    /// This is the BLTouch device class
    /// This class is used to interact directly with the BLTouch hardware via usb virtual serial
    /// </summary>
    public abstract class BlTouchSerialDeviceBase //: IHandleError
    {
        private readonly SerialPort _port = new SerialPort();
        private bool _connected = false;
        private string _portname;

        /// <summary>
        /// Constructor specifying port string at instantiation
        /// </summary>
        public BlTouchSerialDeviceBase(string port)
        {
            _portname = port;
        }

        /// <summary>
        /// Basic constructor (requires autoconnect or manually setting port later)
        /// </summary>
        public BlTouchSerialDeviceBase()
        {
            _portname = "";
        }

#if _WINDOWS_

        /// <summary>
        /// Queries connected serial devices and filters Arduino com port names
        /// </summary>
        /// <returns>List of COM port names as strings</returns>
        public static List<string> GetArduinoDevices()
        {
            ManagementObjectSearcher mbs = new ManagementObjectSearcher("Select * From Win32_SerialPort");
            ManagementObjectCollection mbsList = mbs.Get();

            List<string> ports = new List<string>();

            foreach (ManagementObject mo in mbsList)
            {
                string pnpdeviceid = (string)mo["PNPDeviceID"];
                string[] sp = pnpdeviceid.Split('\\');
                if (sp[1].Contains("&"))
                {
                    string[] usbids = sp[1].Split('&');

                    CultureInfo provider = CultureInfo.InvariantCulture;
                    Int32.TryParse(usbids[0].Substring(4), NumberStyles.HexNumber, provider, out int vid);
                    Int32.TryParse(usbids[1].Substring(4), NumberStyles.HexNumber, provider, out int pid);

                    Trace.WriteLine($"Description: {mo["DeviceID"]} VID: {vid:X} PID: {pid:X}");

                    // PID 0x5740: Firmware Versions 0.0.0.0, 0.0.0.1, 0.0.2, 0.0.3
                    // PID 0x0001: Firmware Versions 0.0.4 and onward
                    if (vid == 0x2341 && (pid == 0x0043))
                    {
                        ports.Add((string)mo["DeviceID"]);
                    }
                }
            }

            return ports;
        }

        /// <summary>
        /// Autoconnect to first available FlashFuse device
        /// </summary>
        /// <returns>Returns bool, true if successful and false is no devices found</returns>
        public bool AutoConnect()
        {
            var ports = GetArduinoDevices();
            if (ports.Count > 0)
            {
                Connect(ports[0]);
                return true;
            }

            return false;
        }

#endif

        /// <summary>
        /// Connect BLTouch and open serial port specified in argument
        /// </summary>
        /// <param name="port">Port name as string in format COMx or /dev/port</param>
        public void Connect(string port)
        {
            _portname = port;
            _port.PortName = _portname;
            Connect();
        }

        /// <summary>
        /// Connect BLTouch and open serial port specified before call
        /// </summary>
        public void Connect()
        {
            _port.PortName = _portname;
            _port.ReadTimeout = 2000;
            _port.WriteTimeout = 100;
            _port.WriteBufferSize = 128;
            _port.BaudRate = 9600;
            _port.Open();
            _connected = true;
        }

        /// <summary>
        /// Disconnect BLTouch and close serial port
        /// </summary>
        public void Disconnect()
        {
            _port.Close();
            _connected = false;
        }

        /// <summary>
        /// Check if BLTouch is connected
        /// </summary>
        /// <returns>Returns true if BLTouch is connected</returns>
        public bool IsConnected()
        {
            lock (_port)
            {
                return _connected && _port.IsOpen;
            }
        }

        /// <summary>
        /// Return serial port BLTouch is set to
        /// </summary>
        /// <returns>String of port name</returns>
        public string GetPortName()
        {
            return _portname;
        }

        /// <summary>
        /// Send a command to BLTouch
        /// </summary>
        /// <param name="c">Command to send to BLTouch</param>
        /// <returns>Returns Response from BLTouch</returns>
        protected FirmwareEnums.Responses SendCommand(FirmwareEnums.Commands c)
        {
            lock (_port)
            {
                try
                {
                    _port.Write(new byte[] { (byte)c }, 0, 1);
                }
                catch (Exception ex)
                {
                    HandleError();
                    Logger.WriteError($"BLTouch SendCommand write: {c}, exception: {ex.Message}");
                    return FirmwareEnums.Responses.NAK;
                    //_port.DiscardOutBuffer();
                }

                byte[] r_arr = new byte[255];

                try
                {
                    // Slow down to allow buffer to fill
                    for (int i = 0; i < 10; i++)
                    {
                        if (_port.BytesToRead >= 1)
                        {
                            break;
                        }
                        Thread.Sleep(10);
                    }

                    int len = _port.Read(r_arr, 0, 1);

                    if((FirmwareEnums.Responses)r_arr[0] != FirmwareEnums.Responses.ACK)
                    {
                        Logger.WriteError($"BLTouch SendCommand read: {c}, NAK");
                        HandleError();
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"BLTouch SendCommand read: {c}, exception: {ex.Message}");
                    HandleError();
                    return FirmwareEnums.Responses.NAK;
                    //_port.DiscardInBuffer();
                }

                return (FirmwareEnums.Responses)r_arr[0];
            }
        }

        protected abstract void HandleError();
    }
}
