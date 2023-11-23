/* BaumerOM20.cs
 * Library for operating the BaumerOM20 OM20 laser distance sensor over Modbus RTU
 * Danny Carey 9/20/2023
 * 
 * Dependencies:
 * - Measurements.cs
 * - Parser.cs
 * 
 * Most important functions are in the Zero Position and Measurements & Metadata sections
 */

using Common.Events;
using MeasurePart.BaumerOm20.Settings;
using Modbus;

namespace MeasurePart.BaumerOM20
{
    public class BaumerOM20Sensor : ModbusRTU
    {
        BaumerOM20Settings Settings;
        private ErrorCallbackDelegate HandleError;

        private BaumerOM20Sensor sensor;

        // constructor
        public BaumerOM20Sensor(ErrorCallbackDelegate callback, BaumerOM20Settings settings) : base(callback, settings)
        {
            HandleError = callback ?? throw new Exception("Missing callback");
            Settings = settings;
        }

        #region Measurements and Metadata

        /// <summary>
        /// Gets a distance reading and all metadata in a single read command
        /// </summary>
        public Measurement GetMeasurement()
        {
            ushort startAddress = 200;
            ushort regCount = 13;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);

            return regs == null ? null : new Measurement(regs);
        }

        /// <summary>
        /// Gets the distance reading from the sensor, but without any metadata.
        /// Can be faster due to less data transmission.
        /// </summary>
        public float GetDistance()
        {
            ushort startAddress = 202;
            ushort regCount = 2;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);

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

            ushort[] regs = ReadHoldingRegisters(startAddress, regCount);

            return Parser.ToUInt16(regs);
        }

        /// <summary>
        /// Sets the modbus slave address (0-255)
        /// </summary>
        public void SetSlaveAddress(byte newAddress)
        {
            if (newAddress < 1 || newAddress > 247)
            {
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.BadSlaveAddress, ModelNames.BaumerOm20,
                                            "Slave address should be in the range [1, 247]");
                HandleError(args);
            }
            else
            {
                ushort startAddress = 1100;
                WriteSingleRegister(startAddress, newAddress);
            }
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

            ushort[] regs = ReadHoldingRegisters(startAddress, regCount);

            return (BaudRate)Parser.ToUInt16(regs);
        }

        /// <summary>
        /// Sets the baudrate for the sensor to use
        /// </summary>
        public void SetBaudRate(BaudRate baudRate)
        {
            ushort startAddress = 1101;
            WriteSingleRegister(startAddress, (ushort)baudRate);
        }

        #endregion

        #region Device Information

        /// <summary>
        /// Sets Sensor back to factory defaults
        /// </summary>
        public void SetToFactoryDefaults()
        {
            ushort startAddress = 503;
            WriteSingleRegister(startAddress, 1);                   // Value written doesn't matter
        }

        public string GetVendorName()
        {
            ushort startAddress = 0;
            ushort regCount = 16;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetVendorText()
        {
            ushort startAddress = 16;
            ushort regCount = 16;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductName()
        {
            ushort startAddress = 32;
            ushort regCount = 26;
            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductID()
        {
            ushort startAddress = 58;
            ushort regCount = 5;
            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetDeviceText()
        {
            ushort startAddress = 63;
            ushort regCount = 32;
            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        // Doesn't seem to return a valid value
        public string GetSerialNumber()
        {
            ushort startAddress = 95;
            ushort regCount = 10;
            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetHardwareRevision()
        {
            ushort startAddress = 105;
            ushort regCount = 5;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        // Doesn't seem to return a valid value
        public string GetFirmwareRevision()
        {
            ushort startAddress = 110;
            ushort regCount = 5;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);
            return Parser.ToString(regs);
        }

        public string GetProductionCode()
        {
            ushort startAddress = 115;
            ushort regCount = 6;

            ushort[] regs = ReadInputRegisters(startAddress, regCount);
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
            WriteSingleRegister(startAddress, (ushort)mode);
        }

        public void SetCustomMedianFilterLength(ushort length)
        {
            if (length < 1 || length > 21)
            {
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.BadMedianFilter, ModelNames.BaumerOm20,
                                            "Median filter length allows a range from 1 to 21");
                HandleError(args);
            }
            else
            {
                ushort startAddress = 102;
                WriteSingleRegister(startAddress, length);
            }
        }

        public void SetCustomAverageFilterLength(ushort length)
        {
            if (length < 1 || length > 256)
            {
                var args = new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.BadAverageFilter, ModelNames.BaumerOm20,
                                            "Average filter length allows a range from 1 to 256");
                HandleError(args);
            }
            else
            {
                ushort startAddress = 103;
                WriteSingleRegister(startAddress, length);
            }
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

            WriteMultipleRegisters(startAddress, data);
        }

        public TriggerMode GetTriggerMode()
        {
            ushort startAddress = 400;
            ushort regCount = 2;

            ushort[] regs = ReadHoldingRegisters(startAddress, regCount);

            return (TriggerMode)Parser.ToInt32(regs);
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

            WriteMultipleRegisters(startAddress, data);
        }

        /// <summary>
        /// Reads the zero position, measured from the front of the sensor.
        /// </summary>
        /// <returns></returns>
        public int GetZeroDistanceMicrons()
        {
            ushort startAddress = 180;
            ushort regCount = 2;

            ushort[] data = ReadInputRegisters(startAddress, regCount);

            return Parser.ToInt32(data);
        }

        /// <summary>
        /// Sets the zero position to the current distance being read by the sensor.
        /// Any number written will trigger the sensor function.
        /// </summary>
        /// <returns></returns>
        public void TeachZeroPosition()
        {
            ushort startAddress = 185;

            WriteSingleRegister(startAddress, 1); //any number will do
        }

        #endregion

        #region Laser Control

        public bool IsLaserOn()
        {
            ushort startAddress = 410;
            ushort[] regs = ReadHoldingRegisters(startAddress, 1);
            return regs[0] != 0;
        }

        public void TurnOnLaser()
        {
            ushort startAddress = 410;
            WriteSingleRegister(startAddress, 1); // 1 = on
        }

        public void TurnOffLaser()
        {
            ushort startAddress = 410;
            WriteSingleRegister(startAddress, 0); // 0 = off
        }

        #endregion
    }
}