using Essentium3D.FilamentBuffer.Enums;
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
