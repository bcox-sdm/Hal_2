using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Linq;
using Essentium3D.Agito.Domain.Configuration;
using System.Text;
using Essentium3D.Agito.ErrorHandler;
using System.Diagnostics;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Class <c>Messenger</c> models the communication hub between the class <c>Controller</c>, the class <c>Axis</c> and the real Agito Controller
    /// </summary>
    public partial class Messenger
    {
        /// <summary>
        /// Default contructor, Initialize CommAPI. missing to define IP address and Controller Type to establish a connection with the controller
        /// </summary>
        public Messenger()
        {
            _commAPI = new CommAPI();
            DisconnectUnlock = true;
            MessageMode = SyncMode.ASYNC;
            CommAPI.OnCommsError += CommAPI_OnCommsError;
            CommAPI.OnPushMessageReceived += CommAPI_OnPushMessageReceived;
            CommAPI.OnResetProgress += CommAPI_OnResetProgress;
        }


        /// <summary>
        /// Initialize CommAPI and defines IPaddress and ControllerType, Messager is ready to establish a connection with controller
        /// </summary>
        /// <param name="type"></param>
        /// <param name="ipAddress"></param>
        public Messenger(ControllerType type, string ipAddress): this()
        {
            IpAddress = ipAddress;
            AACommControllerType = type;
        }

        /// <summary>
        /// Initialize CommAPI and loads configuration 
        /// </summary>
        /// <param name="configuration"></param>
        public Messenger(MessagingConfiguration configuration): this()
        {
            SetParameters(configuration);
        }

    }
}
