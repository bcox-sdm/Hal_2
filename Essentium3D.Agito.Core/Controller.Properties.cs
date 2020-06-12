using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Core;
using System.Collections.Generic;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {

        private bool _sendRegisterInProgress;
        public CNC CNC { get; private set; }
        public AllStatData AllStat { get; private set; }
        private Messenger messenger { get; }
        public int AACommControllerType { get; set; }
        public bool IsConnected { get { return messenger.IsConnected; } }
        public string PropertiesConfigurationFile { get; set; }
        public List<Axis> AxesList { get; set; }
        List<Register> RegistersList { get; set; }
        public int Order { get; set; }
        
    }
}
