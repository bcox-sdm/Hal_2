using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AAComm;
using AAComm.Services;
using AAComm.Shared;


namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        /// <summary>
        /// Set Messenger to syncrhonous or asynchronous send message mode
        /// </summary>
        public bool SyncMode { get; set;}
        
        /// <summary>
        /// Returns if communication is established with Agito Controller
        /// </summary>
        public bool IsConnected => CommAPI.IsConnected;

        /// <summary>
        /// Ip address of the TCP/IP communication with Agito Controller
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Retruns AAComm.CommAPI object
        /// </summary>
        public CommAPI CommAPI { get; }

        /// <summary>
        /// Returns True if AACommServer is running
        /// </summary>
        public bool IsServerRunning => CommAPI.IsAACommServerRunning;

        /// <summary>
        /// Return About information of the Agito Controller
        /// </summary>
        internal ControllerIdentityContainer IdentityContainer => CommAPI.IdentityContainer;

        /// <summary>
        /// File used to configure Messenger with IP address and Agito Controller type
        /// </summary>
        public string PropertiesConfigurationFile { get; set; }

        /// <summary>
        /// Controller Type as defined in Agito documentation
        /// </summary>
        public int AACommControllerType { get; set; }

    }
}
