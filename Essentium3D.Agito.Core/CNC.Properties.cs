//using Essentium.Converter.Agito;
using AAComm.Services;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        private int _freememory;

        public bool Sending { get; private set; }

        public int FreeSpace
        {
            get { return _freememory; }
            set
            {
                if (_freememory != value)
                {
                    _freememory = value;
//                    Logger.WriteLine($"Controller: {_messenger.IpAddress} With {_freememory} of Free Memory");
                }
            }
        }
        public bool StepMode
        {
            get
            {
                return _stepMode;
            }
            set
            {

                _messenger.SendMessage(new AACommMessage(OnStepModeIsCalled, $"ACNCAStepMode, {Convert.ToInt32(value)}"));
                do
                {
                    System.Threading.Thread.Sleep(100);
                } while (_stepMode != value);
            }
        }
    }
}
