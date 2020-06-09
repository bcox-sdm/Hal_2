using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Linq;
using Essentium3D.Agito.Domain.Configuration;
using System.Text;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        /// <summary>
        /// Default contructor, Initialize CommAPI. missing to define IP address and Controller Type to establish a connection with the controller
        /// </summary>
        public Messenger()
        {
            CommAPI = new CommAPI();
        }

        /// <summary>
        /// Initialize CommAPI and defines IPaddress and ControllerType, Messager is ready to establish a connection with controller
        /// </summary>
        /// <param name="type"></param>
        /// <param name="ipAddress"></param>
        public Messenger(int type, string ipAddress): this()
        {
            IpAddress = ipAddress;
            AACommControllerType = type;
        }

        /// <summary>
        /// Initialize CommAPI and loads configuration properties from file
        /// </summary>
        /// <param name="configurationPropertiesFile"></param>
        public Messenger(string configurationPropertiesFile): this()
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            SetParameters(configurationPropertiesFile);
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
