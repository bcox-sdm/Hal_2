using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using System.Linq.Expressions;
using Essentium3D.Agito.ErrorHandler;
using System;
using Essentium3D.Agito.Core.Features;
using Essentium3D.Agito.Core;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Class <c>Controller</c> models an Agito Controller of the Centralized series. The class is a wrapper for all the agito CAN commands that NON-port related. 
    /// This class needs to aggregate a Messenger to be able to communicate with a real controller
    /// The object controller is responsable for:
    /// - CNC methods and Status
    /// - Retrieve information
    /// </summary>
    public partial class Controller
    {
        /// <summary>
        /// Default Constructor with no <c>Messenger</c> or <c>Axis</c> aggregated. Not useful without aggregating a <c>Messenger</c>
        /// </summary>
        public Controller()
        {
        }

        /// <summary>
        /// Constructor capable 
        /// </summary>
        /// <param name="messenger"></param>
        public Controller(Messenger messenger)
        {
            this.Messenger = messenger;
            this.Messenger.MessageMode = SyncMode.SYNC;
            messenger.ConnectionErrorEvent -= OnConnectionErrorHandler;
            messenger.ConnectionErrorEvent += OnConnectionErrorHandler;
            CNCA = new CNC('A', messenger);
            AllStatTimer = new System.Timers.Timer();
            AllStatTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnAllStatTimedEvent);
            DataLogger = new SlowDataLogger(this.Messenger);
            UPManager = new UPManager(this.Messenger);

        }

        /// <summary>
        /// Functional Constructor where registers calls should be done with SendMessage using GenData[] or UserParam[]
        /// </summary>
        /// <param name="messenger"></param>
        /// <param name="axesList"></param>
        public Controller(Messenger messenger, List<Axis> axesList) : this(messenger)
        {
            AxesList = axesList;
        }

        /// <summary>
        /// Full Constructor with calls to registers 
        /// </summary>
        /// <param name="messenger"></param>
        /// <param name="axesList"></param>
        /// <param name="registersList"></param>
        public Controller(Messenger messenger, List<Axis> axesList, List<Register> registersList) : this(messenger, axesList)
        {
            RegistersList = registersList;
        }

        /// <summary>
        /// Full constructor used for Controller Factory, use configuration to preload parameters on controller
        /// </summary>
        /// <param name="configuration"> Used to preload parameters on controller </param>
        /// <param name="messenger"></param>
        /// <param name="axesList"></param>
        /// <param name="registersList"></param>
        public Controller(ControllerConfiguration configuration, Messenger messenger, List<Axis> axesList, List<Register> registersList) : this(messenger, axesList, registersList)
        {
            this.DefaultConfiguration = configuration;
        }

    }
}