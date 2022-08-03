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
    public partial class IOModule : Port
    {
        /// <summary>
        /// Initialize Axis with Axis ID and Messenger without initialize parameters
        /// </summary>
        /// <param name="portId"></param>
        /// <param name="messenger"></param>
        public IOModule(PortId portId, Messenger messenger) : base(portId, messenger)
        {
        }

        public IOModule(Messenger messenger) : base(messenger)
        {
        }

    }
}
