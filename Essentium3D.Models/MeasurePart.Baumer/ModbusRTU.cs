using Common;
using Common.Events;
using MeasurePart.BaumerOM20;
using MeasurePart.BaumerOm20.Settings;
using NModbus;
using NModbus.Serial;
using System.IO.Ports;
using NModbus.Extensions.Enron;

namespace Modbus
{
    public class ModbusRTU : DeviceBase
    {
        private IModbusFactory factory;
        private IModbusSerialMaster master;
        public delegate void ErrorCallbackDelegate(HseEventArgs e);

        private ErrorCallbackDelegate HandleError;

        private SerialPort serialPort;

        BaumerOM20Settings Settings;

        // constructor
        public ModbusRTU(ErrorCallbackDelegate callback, BaumerOM20Settings settings)
        {
            HandleError = callback ?? throw new Exception("Missing callback");
            Settings = settings;
        }

        public void Connect()
        {
            Disconnect();

            serialPort = new SerialPort(Settings.ComPort)
            {
                DataBits = 8,
                StopBits = StopBits.One,
                Parity = Parity.Even,
                BaudRate = 57600,
                ReadTimeout = 3000
            };

            serialPort.Open();

            string s = serialPort.IsOpen ? "open" : "closed";
            Logger.WriteDebug($"Serial on {Settings.ComPort} is {s}");

            factory = new ModbusFactory();
            master = factory.CreateRtuMaster(serialPort);
        }

        public void Disconnect()
        {
            if (master != null)
            {
                master.Dispose();
            }

            if (serialPort != null)
            {
                if (serialPort.IsOpen)
                    serialPort.Close();
            }
        }

        protected ushort[] ReadInputRegisters(ushort startAddress, ushort regCount)
        {
            try
            {
                ushort[] regs = master.ReadInputRegisters(Settings.SlaveAddress, startAddress, regCount);
                return regs;
            }
            catch (Exception e)
            {
                Logger.WriteError($"ReadInputRegisters, {startAddress}, {regCount}, exception: {e}");
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BaumerOm20, "Error Measuring Part Height");
                HandleError(args);
            }
            return null;
        }

        protected ushort[] ReadHoldingRegisters(ushort startAddress, ushort regCount)
        {
            try
            {
                ushort[] regs = master.ReadHoldingRegisters(Settings.SlaveAddress, startAddress, regCount);
                return regs;
            }
            catch (Exception e)
            {
                Logger.WriteError($"ReadHoldingRegisters, {startAddress}, {regCount}, exception: {e}");
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BaumerOm20, "Error Measuring Part Height");
                HandleError(args);
            }
            return null;
        }

        protected void WriteSingleRegister(ushort startAddress, ushort value)
        {
            try
            {
                master.WriteSingleRegister(Settings.SlaveAddress, startAddress, value);
            }
            catch (Exception e)
            {
                Logger.WriteError($"WriteSingleRegister, {startAddress}, {value}, exception: {e}");
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BaumerOm20, "Error Measuring Part Height");
                HandleError(args);
            }
        }

        protected void WriteMultipleRegisters(ushort startAddress, ushort[] value)
        {
            try
            {
                master.WriteMultipleRegisters(Settings.SlaveAddress, startAddress, value);
            }
            catch (Exception e)
            {
                Logger.WriteError($"WriteMultipleRegisters, {startAddress}, {value}, exception: {e}");
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BaumerOm20, "Error Measuring Part Height");
                HandleError(args);
            }
        }
    }
}