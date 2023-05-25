using Essentium3D.Peripherals.LL.SerialFan;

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

        private int Board = 0;
        private byte[] ExpectedResult;
        public void Close()
        {

        }

        public void Open(string Connection)
        {

        }

        public byte[] Read()
        {
           var test  = (ushort)((table[ExpectedResult[0] - 48] << 12) | (table[ExpectedResult[1] - 48] << 8) | (table[ExpectedResult[2] - 48] << 4) | table[ExpectedResult[3] - 48]);

           return ExpectedResult;
        }

        public void Write(ICommunicationCommand command)
        {
            Type type = command.GetType();

            if (type == typeof(ReadCommand))
            {
                Board = ((ReadCommand)command).BoardAddress;
            }
            if (type == typeof(WriteCommand))
            {
                var writeCommand = (WriteCommand)command;
                Board = writeCommand.BoardAddress;
                switch (writeCommand.Register)
                {
                    case FanRegisters.Loopback:
                        ExpectedResult = new byte[] { 65, 53, 52, 49, 0 };
                        break;
                }
            }
        }
    }
}
