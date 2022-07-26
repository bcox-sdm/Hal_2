using EnumsNET;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using System;

namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Class <c>Axis</c> models a Port on an Agito Controller of the Centralized series. The class is a wrapper for all the agito CAN commands that are port related. 
    /// This class needs to aggregate a Messenger to be able to communicate.
    /// </summary>
    public abstract class Port
    {
        /// <summary>
        /// Handles all comunication with AAComm
        /// </summary>
        public Messenger Messenger { get; set; }

        /// <summary>
        /// Use to configure the Port Id of the Axis
        /// </summary>
        public PortId PortId { get; internal set; }

        /// <summary>
        /// Returns Port Id as Char
        /// </summary>
        public char PortIdChar => this.PortId.ToString()[0];

        public Port(Messenger messenger)
        {
            Messenger = messenger ?? throw new ArgumentNullException("Messenger cannot be null.");
            Messenger.MessageMode = SyncMode.SYNC;
        }

        /// <summary>
        /// Initialize Axis with Axis ID and Messenger without initialize parameters
        /// </summary>
        /// <param name="portId"></param>
        /// <param name="messenger"></param>
        public Port(PortId portId, Messenger messenger) : this(messenger)
        {
            PortId = portId;
        }


    }
}
