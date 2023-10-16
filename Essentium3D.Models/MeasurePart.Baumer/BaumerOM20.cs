/* BaumerOM20.cs
 * Library for operating the Baumer OM20 laser distance sensor over Modbus RS485
 * Danny Carey 9/20/2023
 * 
 * Dependencies:
 * - NModbus Library for C# via Nuget (https://github.com/NModbus/NModbus)
 * - NModbus.Serial via Nuget (same project as above)
 * - System.IO.Ports via Nuget (Microsoft)
 * - Measurements.cs
 * - Parser.cs
 * 
 * Most important functions are in the Zero Position and Measurements & Metadata sections
 */

using System;
using NModbus;
using NModbus.Serial;
using NModbus.IO;
using NModbus.Utility;
using System.IO.Ports;
using System.Reflection;
using System.Text;
using System.Net;
using System.Numerics;
using NModbus.Extensions.Enron;

namespace BaumerOM20
{
    public class BaumerOM20Sensor
    {
        private byte slaveAddress;
        private IModbusFactory factory;
        private IModbusSerialMaster master;

        // constructor
        public BaumerOM20Sensor(SerialPort serialPort, byte modbusSlaveAddress = 1)
        {
            factory = new ModbusFactory();
            master = factory.CreateRtuMaster(serialPort);
            slaveAddress = modbusSlaveAddress;
        }

        #region Measurements and Metadata

        /// <summary>
        /// Gets a distance reading and all metadata in a single read command
        /// </summary>
        public Measurement GetMeasurement()
        {
            ushort startAddress = 200;
            ushort regCount = 13;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);

            Measurement m = new Measurement(regs);

            return m;
        }

        /// <summary>
        /// Gets the distance reading from the sensor, but without any metadata.
        /// Can be faster due to less data transmission.
        /// </summary>
        public float GetDistance()
        {
            ushort startAddress = 202;
            ushort regCount = 2;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);

            // Distance [mm]: Address 202-203
            return Parser.ToFloat32(regs);
        }

        #endregion

        #region Communication Parameters

        /* --------------------------------------------
         * Factory settings for the sensor
         * Slave address: 1
         * Baud rate: 57600
         * --------------------------------------------*/

        /// <summary>
        /// Gets the modbus slave address (0-255)
        /// </summary>
        public ushort GetSlaveAddress()
        {
            ushort startAddress = 1100;
            ushort regCount = 1;

            ushort[] regs = master.ReadHoldingRegisters(slaveAddress, startAddress, regCount);

            return Parser.ToUInt16(regs);
        }

        /// <summary>
        /// Sets the modbus slave address (0-255)
        /// </summary>
        public void SetSlaveAddress(byte newAddress)
        {
            if (newAddress < 1 || newAddress > 247)
            {
                throw new ArgumentOutOfRangeException("Slave address should be in the range [1, 247]");
            }

            ushort startAddress = 1100;
            master.WriteSingleRegister(slaveAddress, startAddress, newAddress);
        }

        /// <summary>
        /// Supported values for communication baud rate:
        /// 0 = 38400
        /// 1 = 57600
        /// 2 = 115200
        /// 3 = 230400
        /// </summary>
        public enum BaudRate
        {
            Baud38400 = 0,
            Baud57600 = 1,
            Baud115200 = 2,
            Baud230400 = 3
        }

        /// <summary>
        /// Gets the current baudrate of the sensor
        /// </summary>
        public BaudRate GetBaudRate()
        {
            ushort startAddress = 1101;
            ushort regCount = 1;

            ushort[] regs = master.ReadHoldingRegisters(slaveAddress, startAddress, regCount);

            return (BaudRate)Parser.ToUInt16(regs);
        }

        /// <summary>
        /// Sets the baudrate for the sensor to use
        /// </summary>
        public void SetBaudRate(BaudRate baudRate)
        {
            ushort startAddress = 1101;
            master.WriteSingleRegister(slaveAddress, startAddress, (ushort)baudRate);
        }

        #endregion

        #region Device Information

        public string GetVendorName()
        {
            ushort startAddress = 0;
            ushort regCount = 16;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetVendorText()
        {
            ushort startAddress = 16;
            ushort regCount = 16;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductName()
        {
            ushort startAddress = 32;
            ushort regCount = 26;
            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductID()
        {
            ushort startAddress = 58;
            ushort regCount = 5;
            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetDeviceText()
        {
            ushort startAddress = 63;
            ushort regCount = 32;
            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        // Doesn't seem to return a valid value
        public string GetSerialNumber()
        {
            ushort startAddress = 95;
            ushort regCount = 10;
            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetHardwareRevision()
        {
            ushort startAddress = 105;
            ushort regCount = 5;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        // Doesn't seem to return a valid value
        public string GetFirmwareRevision()
        {
            ushort startAddress = 110;
            ushort regCount = 5;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductionCode()
        {
            ushort startAddress = 115;
            ushort regCount = 6;

            ushort[] regs = master.ReadInputRegisters(slaveAddress, startAddress, regCount);
            return Parser.ToString(regs);
        }

        #endregion

        #region Filtering

        /// <summary>
        /// Selects the signal filter mode from the following options:
        ///  0 = standard,
        ///  1 = high,
        ///  2 = very high,
        ///  3 = highest, **factory default**
        ///  4 = custom,
        /// </summary>
        public enum SignalFilterMode
        {
            Standard, // moving median = 1, moving avg = 1
            High,     // moving median = 9, moving avg = 1
            VeryHigh, // moving median = 9, moving avg = 16
            Highest,  // moving median = 9, moving avg = 128 **factory default**
            Custom
        }

        /// <summary>
        /// Sets the signal filter mode
        /// </summary>
        public void SetSignalFilterMode(SignalFilterMode mode)
        {
            ushort startAddress = 101;
            master.WriteSingleRegister(slaveAddress, startAddress, (ushort)mode);
        }

        public void SetCustomMedianFilterLength(ushort length)
        {
            if (length < 1 || length > 21)
            {
                throw new ArgumentOutOfRangeException("Median filter length allows a range from 1 to 21.");
            }

            ushort startAddress = 102;
            master.WriteSingleRegister(slaveAddress, startAddress, length);
        }

        public void SetCustomAverageFilterLength(ushort length)
        {
            if (length < 1 || length > 256)
            {
                throw new ArgumentOutOfRangeException("Median filter length allows a range from 1 to 256.");
            }

            ushort startAddress = 103;
            master.WriteSingleRegister(slaveAddress, startAddress, length);
        }

        #endregion

        #region Trigger Mode

        public enum TriggerMode
        {
            FreeRunning = 0,
            Interval = 2
        }

        public void SetTriggerMode(TriggerMode mode)
        {
            ushort startAddress = 400;

            ushort[] data = Parser.Int32ToRaw((int)mode);

            master.WriteMultipleRegisters(slaveAddress, startAddress, data);
        }

        public TriggerMode GetTriggerMode()
        {
            ushort startAddress = 400;
            ushort regCount = 2;

            ushort[] regs = master.ReadHoldingRegisters(slaveAddress, startAddress, regCount);

            return (TriggerMode)Parser.ToUInt32(regs);
        }

        #endregion

        #region Zero Position

        // The measured distance value is relative to the set zero point position. By default, the zero position
        // of the sensor coincides with the sensor front and can be set to any value between 0 and the
        // maximum measurement distance of the sensor.

        /// <summary>
        /// Define the Zero position manually, measured from the front of the sensor.
        /// </summary>
        /// <returns></returns>
        public void SetZeroDistanceMicrons(int dist)
        {
            ushort startAddress = 180;

            ushort[] data = Parser.Int32ToRaw(dist);

            master.WriteMultipleRegisters(slaveAddress, startAddress, data);
        }

        /// <summary>
        /// Reads the zero position, measured from the front of the sensor.
        /// </summary>
        /// <returns></returns>
        public void GetZeroDistanceMicrons(int dist)
        {
            ushort startAddress = 180;

            ushort[] data = Parser.Int32ToRaw(dist);

            master.WriteMultipleRegisters(slaveAddress, startAddress, data);
        }

        /// <summary>
        /// Sets the zero position to the current distance being read by the sensor.
        /// Any number written will trigger the sensor function.
        /// </summary>
        /// <returns></returns>
        public void TeachZeroPosition()
        {
            ushort startAddress = 185;

            master.WriteSingleRegister(slaveAddress, startAddress, 1); //any number will do
        }

        #endregion

        #region Laser Control

        public void TurnOnLaser()
        {
            ushort startAddress = 410;
            master.WriteSingleRegister(slaveAddress, startAddress, 1); // 1 = on
        }

        public void TurnOffLaser()
        {
            ushort startAddress = 410;
            master.WriteSingleRegister(slaveAddress, startAddress, 0); // 0 = off
        }

        #endregion
    }
}