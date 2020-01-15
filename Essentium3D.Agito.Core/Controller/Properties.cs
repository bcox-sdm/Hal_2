using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        public CNC CNC { get; private set; }
        public AllStatData AllStat { get; private set; }
        public Messenger Messenger { get; }
        public string IpAddress { get; set; }
        public int AACommControllerType { get; set; }
        public bool IsConnected { get { return Messenger.IsConnected; } }

        public string PropertiesConfigurationFile { get; set; }

        #region Abstract Properties
        List<Axis> AllAxes { get; }
        public List<Axis> CNCAxes { get; }
        #endregion
    }
}
