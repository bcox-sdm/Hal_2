using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasurePart.BaumerOM20
{
    public class Measurement
    {
        // Public getters, private setters.
        // Data is not intended to be updated after a measurement is taken.
        public SignalQualityType SignalQuality { get; private set; }
        public OutputStatus SwitchingOutputStatus { get; private set; }
        public OutputStatus AlarmOutputStatus { get; private set; }
        public float DistanceMillimeters { get; private set; }
        public float MeasurementRateHertz { get; private set; }
        public uint ExposureReserve { get; private set; }
        public uint ResponseDelayMicroseconds { get; private set; }
        public uint TimestampSeconds { get; private set; }
        public uint TimestampMicroseconds { get; private set; }

        // Class constructor.
        // Takes the measurement's raw data array of modbus register values
        // and converts them to a class object with native C# values.
        // Parsing must happpen IN ORDER, as the position in the array is tracked
        // by the index variable.  Each parse function will auto-increment the
        // index based on the length of the variable type.  Check the sensor documentation
        // for the register address maps.
        public Measurement(ushort[] rawData)
        {
            int index = 0;

            // Measured value signal quality : Address 200
            SignalQuality = (SignalQualityType)Parser.ToUInt16(rawData, ref index);

            // Address 201 : Switching and alarm output
            ushort bits = Parser.ToUInt16(rawData, ref index);
            // Bit 0 represents switching output: 0=inactive 1=active
            SwitchingOutputStatus = (OutputStatus)Parser.ExtractBitValue(bits, 0);
            // Bit 1 represents alarm output: 0=inactive 1=active
            AlarmOutputStatus = (OutputStatus)Parser.ExtractBitValue(bits, 1);

            // Distance [mm]: Address 202-203
            DistanceMillimeters = Parser.ToFloat32(rawData, ref index);

            // Measurement rate [Hz] : Address 204-205
            MeasurementRateHertz = Parser.ToFloat32(rawData, ref index);

            // Exposure reserve : Address 206
            ExposureReserve = Parser.ToUInt16(rawData, ref index);

            // Response delay [μs] : Address 207-208
            ResponseDelayMicroseconds = Parser.ToUInt32(rawData, ref index);

            // Time stamp [s] : Address 209-210
            TimestampSeconds = Parser.ToUInt32(rawData, ref index);

            // Time stamp [us] : Address 211-212
            TimestampMicroseconds = Parser.ToUInt32(rawData, ref index);
        }

        public enum SignalQualityType
        {
            OK,
            Weak,
            Critical
        }

        public enum OutputStatus
        {
            Active,
            Inactivea
        }
    }
}