using Common;
using Common.Events;
using Interface_Modbus;
using NModbus;
using NModbus.Message;
using NModbus.Serial;
using System.IO.Ports;

namespace Device_Modbus
{
    public enum ErrorCodes
    {
        PlaceHolder = 1400,
        ErrorOnOpening = 1401,
        ErrorReading = 1402,
        ErrorWriting = 1403,
    }

    public class Modbus : DeviceBase, IModbus
    {
        private static Dictionary<string, ModbusInstance> ModbusList = new Dictionary<string, ModbusInstance>();
        private static object CommLock = new object();              // Used to ensure only one device accesses the bus at a time.  Command-Response.

        private ModelNames ModelName;
        private IModbusSerialMaster master;
        private string BusName;
        public delegate void ErrorCallbackDelegate(HseEventArgs e);

        private ErrorCallbackDelegate RaiseHseEvent;

        private SerialPort serialPort;

        private string ConfigFile;

        private ModbusSettings Settings;

        public bool IsConnected => serialPort != null ? serialPort.IsOpen : false;

        /// <summary>
        /// Modbus Constructor
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="configFile">Path to config file to use</param>
        /// <param name="callback"></param>
        /// <exception cref="Exception"></exception>
        public Modbus(ModelNames modelName, string configFile, ErrorCallbackDelegate callback)
        {
            ModelName = modelName;
            ConfigFile = configFile;
            RaiseHseEvent = callback ?? throw new Exception("Missing callback");
        }

        /// <summary>
        /// Connect to existing or new new Modbus RTU master of name specified in settings
        /// 
        /// Note errors are logged, but not reported to the user.  Calling program should handle exceptions
        /// </summary>
        /// <returns>True = success</returns>
        public bool Connect(string busName)
        {
            BusName = busName.ToLower();
            var CompleteFilePath = Path.Combine(Path.GetDirectoryName(ConfigFile), $"Modbus-{busName}.json");
            Logger.WriteDebug($"Opening Modbus config file: {CompleteFilePath}");
            Settings = ModbusSettings.Load(CompleteFilePath).Save();

            Disconnect();

            try
            {
                lock (CommLock)
                {
                    ModbusInstance thisInstance;
                    if (ModbusList.TryGetValue(BusName, out thisInstance))
                    {
                        thisInstance.Count++;
                        master = thisInstance.Master;
                        serialPort = thisInstance.serialPort;
                    }
                    else
                    {
                        Logger.WriteDebug($"Opening new Modbus: {busName}");

                        serialPort = new SerialPort(Settings.ComPort)
                        {
                            DataBits = 8,
                            StopBits = StopBits.One,
                            Parity = Parity.Even,
                            BaudRate = Settings.BaudRate,
                            ReadTimeout = 3000
                        };

                        serialPort.Open();

                        IModbusFactory factory = new ModbusFactory();
                        master = factory.CreateRtuMaster(serialPort);
                        ModbusList.Add(BusName, new ModbusInstance(BusName, master, serialPort));
                    }
                }
            } 
            catch (Exception ex) 
            {
                Logger.WriteError($"Error opening Modbus on {Settings.ComPort}: \n{ex}");
            }
            var s = IsConnected ? "open" : "closed";
            Logger.WriteDebug($"Modbus {busName} {s} on port {Settings.ComPort}");
            return IsConnected;
        }

        /// <summary>
        /// Disconnect from serial bus, close bus if no more connected.
        /// 
        /// Note errors are logged, but not reported to the user
        /// </summary>
        public void Disconnect()
        {
            lock (CommLock)
            {
                try
                {
                    ModbusInstance thisInstance;
                    if (ModbusList.TryGetValue(BusName, out thisInstance))
                    {
                        thisInstance.Count--;
                        if (thisInstance.Count == 0)
                        {
                            if (thisInstance.serialPort != null)
                            {
                                if (thisInstance.serialPort.IsOpen)
                                    thisInstance.serialPort.Close();
                            }
                            ModbusList.Remove(thisInstance.BusName);
                        }
                    }
                    else
                    {
                        Logger.WriteDebug($"{BusName} is not connected.");
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"Error opening Modbus on {Settings.ComPort}: \n{ex}");
                }
            }
        }

        public void WriteSingleCoil(ushort address, bool value)
        {
            try
            {
                lock (CommLock)
                {
                    master.WriteSingleCoil(Settings.SlaveAddress, address, value);
                }
            }
            catch (Exception e)
            {
                Logger.WriteError($"WriteSingleCoil, {address}, {value}, exception: {e}");
                throw e;
            }
        }

        /// <summary>
        /// Read Input Register
        /// Note errors are logged, but not reported to the user.  Calling program should handle exceptions
        /// </summary>
        /// <param name="startAddress"></param>
        /// <param name="regCount"></param>
        /// <returns>register(s) read, null if error</returns>
        public ushort[] ReadInputRegisters(ushort startAddress, ushort regCount)
        {
            try
            {
                lock (CommLock)
                {
                    ushort[] regs = master.ReadInputRegisters(Settings.SlaveAddress, startAddress, regCount);
                    return regs;
                }
            }
            catch (Exception e)
            {
                Logger.WriteError($"ReadInputRegisters, {startAddress}, {regCount}, exception: {e}");
                throw e;
            }
        }

        /// <summary>
        /// Read Holding Register
        /// 
        /// Note errors are logged, but not reported to the user.  Calling program should handle exceptions
        /// </summary>
        /// <param name="startAddress"></param>
        /// <param name="regCount"></param>
        /// <returns>register(s) read, null if error</returns>
        public ushort[] ReadHoldingRegisters(ushort startAddress, ushort regCount)
        {
            try
            {
                lock (CommLock)
                {
                    ushort[] regs = master.ReadHoldingRegisters(Settings.SlaveAddress, startAddress, regCount);
                    return regs;
                }
            }
            catch (Exception e)
            {
                Logger.WriteError($"ReadHoldingRegisters, {startAddress}, {regCount}, exception: {e}");
                throw e;
            }
        }

        /// <summary>
        /// Write Single Register
        /// 
        /// Note errors are logged, but not reported to the user.  Calling program must handle exceptions generated
        /// 
        /// </summary>
        /// <param name="startAddress"></param>
        /// <param name="value"></param>
        public void WriteSingleRegister(ushort startAddress, ushort value)
        {
            try
            {
                lock (CommLock)
                {
                    master.WriteSingleRegister(Settings.SlaveAddress, startAddress, value);
                }
            }
            catch (Exception e)
            {
                Logger.WriteError($"WriteSingleRegister, {startAddress}, {value}, exception: {e}");
                throw e;
            }
        }

        /// <summary>
        /// Write multiple registers
        /// 
        /// Note errors are logged, but not reported to the user.  Calling program should handle exceptions
        /// </summary>
        /// <param name="startAddress"></param>
        /// <param name="value"></param>
        /// <returns>True if success</returns>
        public void WriteMultipleRegisters(ushort startAddress, ushort[] value)
        {
            try
            {
                lock (CommLock)
                {
                    master.WriteMultipleRegisters(Settings.SlaveAddress, startAddress, value);
                }
            }
            catch (Exception e)
            {
                Logger.WriteError($"WriteMultipleRegisters, {startAddress}, {value}, exception: {e}");
                throw e;
            }
        }
    }

    internal class ModbusInstance
    {
        public string BusName;
        public IModbusSerialMaster Master;
        public SerialPort serialPort;
        public int Count = 1;

        public ModbusInstance(string busName, IModbusSerialMaster master, SerialPort port)
        {
            BusName = busName;
            Master = master;
            serialPort = port;
        }
    }
}