using Essentium.Communications;
using Essentium3D.Agito.Domain;
using Essentium3D.Peripherals.LL.SerialFan;
using System.Text;

namespace Essentium3D.Hse240.API.Emulators
{
    public class SerialPwmDeviceV1Emulator : ICommunicationHandler
    {

        private static byte[] table = new byte[24]
        {
            0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
            0, 0, 0, 0, 0, 0, 0, 10, 11, 12,
            13, 14, 15, 16
        };

        public bool IsOpen => true;

        public bool CanRead => true;

        public bool CanReadLoopback => true;

        public int BytesToRead => throw new NotImplementedException();

        public Func<List<string>> GetPorts { get; set; } =() => new List<string>() {"Port1" };

        private int Board = 0;
        private byte[] ExpectedResult = new byte[] { 65, 53, 52, 49, 0 };
        public void Close()
        {

        }

        public void Open(string Connection)
        {

        }

        public int Read(ref byte[]  r_arr)
        {
           var test  = (ushort)((table[ExpectedResult[0] - 48] << 12) | (table[ExpectedResult[1] - 48] << 8) | (table[ExpectedResult[2] - 48] << 4) | table[ExpectedResult[3] - 48]);
            r_arr = (byte[])ExpectedResult.Clone();
           return test;
        }


        int WriteCommand = 0; 
        public void Write(byte[] bytes)
        {
            if (bytes[0] == 114) {
                return; 
            }

            var command = int.Parse(Encoding.ASCII.GetString(bytes.Skip(3).Take(2).ToArray()), System.Globalization.NumberStyles.HexNumber);
            var test = Encoding.ASCII.GetBytes($"{(byte)FanRegisters.Loopback:X2}\r");
            

                Board =1;
                switch (command)
                {
                    case (int)FanRegisters.Loopback:
                        ExpectedResult = new byte[] { 65, 53, 52, 49, 0 };
                        break;
                }
            
        }

        public void ClearSendBuffer()
        {
             
        }
    }
}
