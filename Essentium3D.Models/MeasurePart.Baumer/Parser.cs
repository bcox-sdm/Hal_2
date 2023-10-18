using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MeasurePart.BaumerOM20
{
    internal class Parser
    {
        public static ushort ToUInt16(ushort[] data, ref int index)
        {
            return (data == null) ? (ushort) 0 : data[index++];
        }

        public static ushort ToUInt16(ushort[] data)
        {
            return (data == null) ? (ushort)0 : data[0];
        }

        public static uint ToUInt32(ushort[] data, ref int index)
        {
            if (data == null)
                return 0;

            uint result = (uint)((data[index + 1] << 16) | data[index]);
            index += 2;
            return result;
        }

        public static uint ToUInt32(ushort[] data)
        {
            return (data == null) ? (ushort)0 : (uint)((data[1] << 16) | data[0]);
        }

        public static ushort[] Int32ToRaw(int num)
        {
            UInt16 highOrderWord = (ushort)(num >> 16);
            UInt16 lowOrderWord = (ushort)(num & 0xFFFF);
            ushort[] data = { highOrderWord, lowOrderWord };

            return data;
        }

        public static float ToFloat32(ushort[] data, ref int index)
        {
            if (data == null)
                return 0;

            ushort[] floatData = new ushort[2] { data[index], data[index + 1] }; // Reverse order for little-endian
            byte[] floatBytes = floatData.SelectMany(BitConverter.GetBytes).ToArray();
            float result = BitConverter.ToSingle(floatBytes, 0); //convert to float
            index += 2;
            return result;
        }

        // For reading single values with no index incrementing help
        public static float ToFloat32(ushort[] data)
        {
            if (data == null)
                return 0;

            ushort[] floatData = new ushort[2] { data[0], data[1] }; // Reverse order for little-endian
            byte[] floatBytes = floatData.SelectMany(BitConverter.GetBytes).ToArray();
            float result = BitConverter.ToSingle(floatBytes, 0);
            return result;
        }

        public static int ExtractBitValue(uint data, int bitPosition)
        {
            // Verify the range is valid
            if (bitPosition < 0 || bitPosition > 31)
            {
                throw new ArgumentOutOfRangeException(nameof(bitPosition), "Bit position must be between 0 and 31.");
            }

            return (data & (1u << bitPosition)) == 0 ? 0 : 1;
        }

        public static string ToString(ushort[] data)
        {
            if (data == null)
                return "";

            byte[] bytes = data.SelectMany(BitConverter.GetBytes).ToArray();
            return Encoding.ASCII.GetString(bytes).TrimEnd('\0'); // Removing any trailing null characters
        }
    }
}
