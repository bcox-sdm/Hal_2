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
    public partial class Axis
    {
        /// <summary>
        /// Initialize Axis with Axis ID and Messenger without initialize parameters
        /// </summary>
        /// <param name="portId"></param>
        /// <param name="messenger"></param>
        public Axis(PortId portId, Messenger messenger)
        {
            this.PortId = portId;
            this.Messenger = messenger;
            this.Messenger.MessageMode = SyncMode.SYNC;
            ErrorMap = new Features.ErrorMapping(this);
            

        }

        /// <summary>
        /// Initialize Axis with <paramref name="configuration"/> and <paramref name="messenger"/>
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="messenger"></param>
        public Axis(AxisConfiguration configuration, Messenger messenger)
        {
            this.Messenger = messenger;
            this.Messenger.MessageMode = SyncMode.SYNC;
            this.InitialConfiguration = configuration;
            SetParameters(InitialConfiguration);
			ErrorMap = new Features.ErrorMapping(this);
        }

    }
}
