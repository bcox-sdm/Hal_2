using Essentium.Communications;
using Essentium3D.Support.Interfaces;
using System.Text;
using static Essentium3D.IOBoard.IOBoardLib.Enums.FirmwareEnums;

namespace Essentium3D.Hse240.API.Emulators
{
    public class IOBoardV1Emulator : ICommunicationHandler
    {
        // Create Cross Function for module and command
        private readonly Func<byte[],byte[]>[,] funcs ;
        public IOBoardV1Emulator() {
            funcs = new Func< byte[],byte[]>[15, 18];
            int x, y = 0;
            for  (x = 0; x < 15; x++)
            {
                for (y = 0; y < 18; y++) {
                    funcs[x, y] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes(string.Empty);

                }

            }
                
            

            //Configure Methods
            //Board Methods
            funcs[11,1]= (byte[] args)=> System.Text.Encoding.ASCII.GetBytes("999.999.999.999");
            funcs[11, 3] = (byte[] args) => new byte[] {255};

            //DRYER Methods
            funcs[1, 3] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[1, 0] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("");
            funcs[1, 1] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("");


            //HMI_BUTTONS Methods
            funcs[2, 0] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[2, 1] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[2, 2] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[2, 3] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[2, 4] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            funcs[2, 5] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("1");
            


            //HEARTBEAT Methods
            funcs[14, 0] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("");

            //DOOR Methods
            funcs[13, 0] = (byte[] args) =>
            {
                _isDoorLow = true; 
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[13, 1] = (byte[] args) => 
            {
                _isDoorLow = false;
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[13, 2] = (byte[] args) => System.Text.Encoding.ASCII.GetBytes("2");

            //BEDIN Methods
            funcs[7, 0] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIn.CurrentTem).Reverse().ToArray();
            funcs[7, 3] = (byte[] args) =>
            {
                _bedIn.IsEnable = true;
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[7, 4] = (byte[] args) => {
                _bedIn.IsEnable = false;

                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[7, 5] = (byte[] args) => {
                _bedIn.TargetTemperature = (ushort)((args[0] << 8) | args[1]);
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[7, 8] = (byte[] args) => {
                byte[] tmp = new byte[7];
                tmp[6] = (byte) (_bedIn.IsEnable ? 1 : 0);
                BitConverter.GetBytes((ushort)_bedIn.CurrentTem).CopyTo(tmp, 0);
                return tmp;
            };
            funcs[7, 10] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIn.CurrentTem).Reverse().ToArray();


            //BEDOUT Methods
            funcs[8, 0] = (byte[] args) => BitConverter.GetBytes((ushort)_bedOut.CurrentTem).Reverse().ToArray();
            funcs[8, 3] = (byte[] args) =>
            {
                _bedOut.IsEnable = true;
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[8, 4] = (byte[] args) => {
                _bedOut.IsEnable = false;

                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[8, 5] = (byte[] args) => {
                _bedOut.TargetTemperature = (ushort)((args[0] << 8) | args[1]);
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[8, 8] = (byte[] args) => {
                byte[] tmp = new byte[7];
                tmp[6] = (byte)(_bedOut.IsEnable ? 1 : 0);
                BitConverter.GetBytes((ushort)_bedOut.CurrentTem).CopyTo(tmp, 0);
                return tmp;
            };
            funcs[8, 10] = (byte[] args) => BitConverter.GetBytes((ushort)_bedOut.CurrentTem).Reverse().ToArray();

            //IR1 Methods
            funcs[9, 0] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIr1.CurrentTem).Reverse().ToArray();
            funcs[9, 3] = (byte[] args) =>
            {
                _bedIr1.IsEnable = true;
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[9, 4] = (byte[] args) => {
                _bedIr1.IsEnable = false;

                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[9, 5] = (byte[] args) => {
                _bedIr1.TargetTemperature = (ushort)((args[0] << 8) | args[1]);
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[9, 8] = (byte[] args) => {
                byte[] tmp = new byte[7];
                tmp[6] = (byte)(_bedIr1.IsEnable ? 1 : 0);
                BitConverter.GetBytes((ushort)_bedIr1.CurrentTem).CopyTo(tmp, 0);
                return tmp;
            };
            funcs[9, 10] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIr1.CurrentTem).Reverse().ToArray();

            //IR2 Methods
            funcs[10, 0] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIr2.CurrentTem).Reverse().ToArray();
            funcs[10, 3] = (byte[] args) =>
            {
                _bedIr2.IsEnable = true;
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[10, 4] = (byte[] args) => {
                _bedIr2.IsEnable = false;

                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[10, 5] = (byte[] args) => {
                _bedIr2.TargetTemperature = (ushort)((args[0] << 8) | args[1]);
                return System.Text.Encoding.ASCII.GetBytes("");
            };
            funcs[10, 8] = (byte[] args) => {
                byte[] tmp = new byte[7];
                tmp[6] = (byte)(_bedIr2.IsEnable ? 1 : 0);
                BitConverter.GetBytes((ushort)_bedIr2.CurrentTem).CopyTo(tmp, 0);
                return tmp;
            };
            funcs[10, 10] = (byte[] args) => BitConverter.GetBytes((ushort)_bedIr2.CurrentTem).Reverse().ToArray();

        }

        
        public bool IsOpen => true;

        public bool CanRead => true;

        public bool CanReadLoopback => true;

        public int BytesToRead => 255;

        public Func<List<string>> GetPorts { get; set; } = () => new List<string>() { "Port1" };


        private bool _isDoorLow= false;
        private TemperatureControl _bedIn = new TemperatureControl();
        private TemperatureControl _bedOut = new TemperatureControl();
        private TemperatureControl _bedIr1 = new TemperatureControl();
        private TemperatureControl _bedIr2 = new TemperatureControl();


        public void ClearSendBuffer()
        {
             
        }

        public void Close()
        {
            
        }

        public void Open(string Connection)
        {
            
        }

        public int Read(ref byte[] r_arr)
        {
            byte[] result = new byte[255];
            lock (commands)
            {
                Tuple<byte, byte, byte[]> command = commands.Dequeue();

                var args = command.Item3;
                result[0] = command.Item1;
                result[1] = command.Item2;
                result[2] = 0;

                var processResult = funcs[result[0], result[1]](args);
                
                result[3] = (byte)processResult.Length;
                processResult.CopyTo(result, 4);

                result.CopyTo(r_arr, 0);

            }
            return result[3]+3;
        }


        private Queue<Tuple<byte, byte, byte[]>> commands = new Queue<Tuple<byte, byte, byte[]>>();
        
        public void Write(byte[] bytes)
        {
            lock (commands)
            {
                if (bytes[0] == 14) {
                    return; 
                }
                commands.Enqueue(new Tuple<byte, byte, byte[]>( bytes[0], bytes[1],bytes.Skip(3).ToArray()));
            }
        }
    }
}
