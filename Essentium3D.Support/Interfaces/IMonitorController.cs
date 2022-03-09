using Essentium3D.Support.Enumerations;

namespace Essentium3D.Support.Interfaces
{
    public interface IMonitorController
    {
        #region Properties

        /// <summary>
        /// Represents a value setting the limit of the polling interval in ms. 
        /// </summary>
        int PollingIntervalMinimum { get; }

        /// <summary>
        /// Represents a value that sets the actual polling interval in ms. 
        /// </summary>
        int LastPollingInterval { get; }

        /// <summary>
        /// Represents a property that returns the state of the IExchangeClient rest client. 
        /// </summary>
        ControllerState State { get; }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Represents a method that starts polling the IExchangeClient for Tick data.
        /// </summary>
        void Start(bool sync);

        /// <summary>
        /// Represents a method that stops polling the IExchangeClient for Tick data.
        /// </summary>
        void Stop(bool sync);

        /// <summary>
        /// Represents a method that pauses polling the IExchangeClient object for Tick data. 
        /// </summary>
        void Pause(bool sync);

        /// <summary>
        /// Represents a method that resumes polling the IExchangeClient object for Tick data.
        /// </summary>
        void Resume(bool sync);

        #endregion Methods
    }
}
