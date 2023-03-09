using ClearCoreStandAlone;
using Essentium3D.FilamentBuffer.Enums;
using Essentium3D.FilamentBuffer.Interfaces;
using Essentium3D.Hardware.Models;
using System;
using System.Globalization;

namespace Essentium3D.FilamentBuffer.Models
{
    public class SmartFeeder : AutoBufferBase
    {
        ClearCoreClient _clearcore;
        string clearCoreMessage;
        public SmartFeeder(string ipAddress)
        {
            _clearcore = new ClearCoreClient ("172.1.1.8", 8888);
            _clearcore.Connect();
            _clearcore.DataReceived += Client_DataReceived;

        }
        private static void Client_DataReceived(object? sender, string e)
        {
            Console.WriteLine(e);
            
        }

        public override Version GetVersion()
        {
            _clearcore.Send("GETVERSION");

            if (clearCoreMessage.Contains("Version"))
                return new Version(clearCoreMessage);

            return new Version(1,0,0,0);

        }
        public bool CanisterLoad(Feeder canisterNum, string canisterMaterial)
        {
            throw new NotImplementedException();
        }

        public bool CanisterUnload(Feeder canisterNum, string canisterMaterial)
        {
            throw new NotImplementedException();
        }

        public bool FilamentSwap(Feeder activeCanBeforeSwap)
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
