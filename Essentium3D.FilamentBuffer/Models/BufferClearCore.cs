using Essentium3D.FilamentBuffer.Interfaces;
using Essentium3D.Hardware.Models;

namespace Essentium3D.FilamentBuffer.Models
{
    public class BufferClearCore : AutoBufferBase
    {
        ClearCore _clearcore;
        string _ipAddress;
        public BufferClearCore(string ipAddress)
        {
            _ipAddress = ipAddress;
            _clearcore = new ClearCore(ipAddress, 8888, "172.1.1.100", 8889);
            _clearcore.MessageReceived += _clearcore_MessageReceived;
        }

        private void _clearcore_MessageReceived(object sender, string e)
        {
            MonitorCanister(e);
        }

        public override Version GetVersion()
        {
            //FirmwareResponse response = _clearcore.SendMessage(FilamentBufferCommands.GET_VERSION, 100);

            //if(response.Contains("V")) 
            //        version = clearcoreMsg.Remove;

            return new Version("0.0.0");
        }
        public bool CanisterLoad(Feeder canisterNum, string canisterMaterial)
        {
            throw new NotImplementedException();
        }

        public bool CanisterUnload(Feeder canisterNum, string canisterMaterial)
        {
            throw new NotImplementedException();
        }

        public bool FillamentSwap(Feeder activeCanBeforeSwap)
        {
            throw new NotImplementedException();
        }

        void MonitorCanister(string _clearCoreMsg)
        {

            if (_clearCoreMsg == "Feeder1_ReadyState")
            {
                UpdateCanisterState(Feeder.ONE, FeederState.Preloaded);
            }
            else if (_clearCoreMsg == "Feeder2_ReadyState")
            {
                UpdateCanisterState(Feeder.TWO, FeederState.Preloaded);
            }
            else if (_clearCoreMsg == "Feeder3_ReadyState")
            {
                UpdateCanisterState(Feeder.THREE, FeederState.Preloaded);
            }
            else if (_clearCoreMsg == "Feeder4_ReadyState")
            {
                UpdateCanisterState(Feeder.FOUR, FeederState.Preloaded);
            }
            else if (_clearCoreMsg == "Feeder1_EmptyState")
            {
                UpdateCanisterState(Feeder.ONE, FeederState.NotLoaded);
            }
            else if (_clearCoreMsg == "Feeder2_EmptyState")
            {
                UpdateCanisterState(Feeder.TWO, FeederState.NotLoaded);
            }
            else if (_clearCoreMsg == "Feeder3_EmptyState")
            {
                UpdateCanisterState(Feeder.THREE, FeederState.NotLoaded);
            }
            else if (_clearCoreMsg == "Feeder4_EmptyState")
            {
                UpdateCanisterState(Feeder.FOUR, FeederState.NotLoaded);
            }
            else if (clearCoreMessage == "Received Test")
            {
                Console.WriteLine("Recieved CC msg: " + clearCoreMessage);
            }
        }

        public override void UnloadCanister(int canisterId)
        {
            throw new NotImplementedException();
        }

        public override void LoadCanister(int canisterId)
        {
            throw new NotImplementedException();
        }
    }


}
}
