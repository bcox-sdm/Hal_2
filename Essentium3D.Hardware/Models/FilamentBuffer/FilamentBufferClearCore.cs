using AAComm.Services;
using Essentium3D.Hardware.Models;
using Essentium3D.Hardware.Models.FilamentBuffer;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Settings;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240
{
    public class FilamentBufferClearCore : IAutoFilamentSwap
    {
        ClearCore _clearcore;
        string _ipAddress;
        public FilamentBufferClearCore(string ipAddress)
        {
            _ipAddress = ipAddress;
            _clearcore = new ClearCore(ipAddress, 8888, "172.1.1.100", 8889);
            _clearcore.MessageReceived += _clearcore_MessageReceived;
        }

        private void _clearcore_MessageReceived(object sender, string e)
        {
            MonitorCanister(e);
        }

        public Version GetVersion()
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
    }
        

    }
}
