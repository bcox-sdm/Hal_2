using AAComm.Services;
using AAComm.Shared;
using Essentium3d.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        private Messenger _messenger;
        private bool _stepMode;

        public CNC(Messenger messenger)
        {
            _messenger = messenger;
            _stepMode = true;
            FreeSpace = 1000;
            Task.Run(() =>
            {
                //GetFreeSpace();
                
            });

        }
    }
}
