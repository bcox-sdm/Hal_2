using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Features;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Corner;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        /// <summary>
        /// Timer that controls the request rate for AllStat.
        /// </summary>
        private System.Timers.Timer AllStatTimer;

        /// <summary>
        /// Flag to indicate if Allstat is valid
        /// </summary>
        public bool IsAllStatValid { get; set; } = false;

        /// <summary>
        /// Contains the default parameters loaded from the configuration file
        /// </summary>
        public ControllerConfiguration InitialConfiguration { get; set; }

        #region Composition Objects

        /// <summary>
        /// Object that contais all Agito FIFO Commands
        /// </summary>
        public FIFO FIFOmanager { get; set; } = new FIFO();

        /// <summary>
        /// Object that models the CNC functions inside the Agito Controller
        /// </summary>
        public CNC CNCA { get; internal set; }
        public CNC CNCB { get; internal set; }

        #endregion

        #region Features

        /// <summary>
        /// Manages the slow logger of agito controller
        /// </summary>
        public SlowDataLogger DataLogger { get; set; }

        /// <summary>
        /// Manages the User Programs of agito controller
        /// </summary>
        public UPManager UPManager { get; set; }   
        #endregion

        #region AllStat Parameters
        /// <summary>
        /// Contains all the values of the controller at the moment of acquisition, the refresh rate is configured with
        /// </summary>
        public AllStatData AllStat { get; internal set; }

        /// <summary>
        /// Interrupt thread until all stat is refreshed
        /// </summary>
        public void WaitNewAllStat()
        {
            var startTime = Time;
            while(startTime == Time)
            {
                Thread.Sleep(100);
            }
        }

        /// <summary>
        /// Configures the refresh rate in milliseconds to pull AllStat data
        /// </summary>
        public int AllStatRefreshPeriod { get; set; } = 500;

        /// <summary>
        /// Error Status of User Programs in Controller
        /// </summary>
        public List<int> ProgError { get; private set; } = new List<int>();


        /// <summary>
        /// Status of User Programs in Controller
        /// </summary>
        public int[] ProgStatus { get; private set; } = new int[8];

        
        /// <summary>
        ///  True if controller found an error on any axes
        /// </summary>
        public bool AxesError { get; set; } = false;

        /// <summary>
        ///  True if controller found an error
        /// </summary>
        public bool ControllerError { get; set; } = false;

        #endregion

        #region Async Support Properties
        /// <summary>
        /// Signals when register Async call is returned, could be used for an await call.
        /// </summary>
        private bool _sendRegisterInProgress;

        #endregion

        #region Aggregated Objects

        /// <summary>
        /// Aggregated object which is used to communicated with the Agito Controller
        /// </summary>
        public Messenger Messenger { get; }

        #endregion

        #region Agito Controller Properties
        public Version FirmwareVersion => Messenger.CommAPI.IdentityContainer.FirmwareSystemVersion;

        /// <summary>
        /// Retrieve all the controller information.
        /// </summary>
        public ControllerIdentityContainer About => Messenger.CommAPI.IdentityContainer;

        /// <summary>
        /// Time is a read only parameter that holds the time in seconds since power on.
        /// </summary>
        public int Time { get; internal set; }

        /// <summary>
        /// Returns the controller type
        /// </summary>
        public ControllerType ControllerType => (ControllerType)Messenger.CommAPI.CurrentConnectionData.ControllerType;

        /// <summary>
        /// Returns connection status of controller
        /// </summary>
        public bool IsConnected => Messenger.IsConnected;

        /// <summary>
        /// Returns true if all axes for this controller are enabled
        /// </summary>
        public bool IsEnabled
        {
            get
            {
                bool enabled = true;
                AxesList.ForEach(a => enabled &= a.IsEnabled);
                return enabled;
            }
        }

        /// <summary>
        /// Returns true if all axes for this controller are commutated
        /// </summary>
        public bool IsCommutated
        {
            get
            {
                bool commutated = true;
                AxesList.ForEach(a => commutated &= a.IsCommutated);
                return commutated;
            }
        }

        /// <summary>
        /// Returns true if all axes for this controller are homed
        /// </summary>
        public bool IsHomed
        {
            get
            {
                bool homed = true;
                AxesList.ForEach(a => homed &= a.IsHomeSuccessful);
                return homed;
            }
        }

        #endregion

        #region Lists
        /// <summary>
        /// Return all the aggregated <c>Axis</c> to the controller
        /// </summary>
        public List<Axis> AxesList { get; set; }

        #endregion
        
    }
}
