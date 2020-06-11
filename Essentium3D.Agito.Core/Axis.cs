using EnumsNET;
using Essentium3D.Agito.Domain;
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
        /// Initialize Axis and UserUnits
        /// </summary>
        public Axis()
        {
            this.UserUnits = new UserUnits();
            Status = ON_OFF.OFF;
        }

        /// <summary>
        /// Initialize Axis with Axis ID and Messenger without initialize parameters
        /// </summary>
        /// <param name="axisId"></param>
        /// <param name="messenger"></param>
        public Axis(char axisId, Messenger messenger) : this()
        {
            this.Messenger = messenger;
            Id = axisId;

        }

        /// <summary>
        /// Initialize Axis with <paramref name="configuration"/> and <paramref name="messenger"/>
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="messenger"></param>
        public Axis(AxisConfiguration configuration, Messenger messenger) : this()
        {
            SetParameters(configuration);
            this.Messenger = messenger;
        }


    }
}
