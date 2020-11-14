using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

using AAComm;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain;
using System.Threading;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Domain
{
    public partial class Messenger
    {
        private SyncMode _messageMode;
        /// <summary>
        /// Set Messenger to syncrhonous or asynchronous send message mode, the function SendMessage will change depending of this value
        /// </summary>
        public SyncMode MessageMode {
            get { return _messageMode; }
            set {
                switch(value)
                {
                    case SyncMode.ASYNC:
                        SendMessage = AsyncSendMessage;
                        break;
                    case SyncMode.SYNC:
                        SendMessage = SyncSendMessage;
                        break;
                }
                _messageMode = value;
            }
        }
        
        /// <summary>
        /// Returns if communication is established with Agito Controller
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        /// Ip address of the TCP/IP communication with Agito Controller
        /// </summary>
        public string IpAddress { get; set; }


        private CommAPI _commAPI { get; }

        private bool DisconnectUnlock { get; set; }

        /// <summary>
        /// Retruns AAComm.CommAPI object
        /// </summary>
        public CommAPI CommAPI
        {
            get
            {
                if(!SpinWait.SpinUntil(() => DisconnectUnlock, 10000))
                {
                    throw new AgitoException(AgitoWrapperErrorCodes.NOT_CONNECTED, "CommAPI lock timed out");
                }
                return _commAPI;
            }
        }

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
        public ControllerType AACommControllerType { get; set; }

    }
}
