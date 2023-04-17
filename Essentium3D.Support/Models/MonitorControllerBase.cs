using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class MonitorControllerBase : IMonitorController, IDisposable
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Developer:
         *		[None]
         *		
         *	Application:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        public event EventHandler<StateChangingEventArgs> StateChanging;
        public event EventHandler<StateChangedEventArgs> StateChanged;
        public event EventHandler<int> PollingUpdated;

        private System.Diagnostics.Stopwatch _stopWatch = new System.Diagnostics.Stopwatch();
        private readonly int _pollingIntervalMinimum;
        private readonly object _lock = new object();
        private ControllerState _currentRunState;
        private ControllerState _targetRunState;
        private ControllerSubState SubState;
        private int _nextInterval;
        private bool _disposed;

        #endregion Members

        #region Properties

        public ControllerState State { get => GetState(); private set => SetState(value); }

        public int NextPollingInterval { get => GetNextInterval(); set => SetNextInterval(value); }

        public int PollingIntervalMinimum => _pollingIntervalMinimum;

        public int LastPollingInterval { get; private set; }

        #endregion Properties

        #region Constructor

        public MonitorControllerBase(int intervalMilliseconds) : this(TimeSpan.FromMilliseconds(intervalMilliseconds))
        {

        }

        public MonitorControllerBase(TimeSpan interval)
        {
            State = ControllerState.Stopped;

            _pollingIntervalMinimum = Math.Max((int)Math.Round(interval.TotalMilliseconds), 0);
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~MonitorControllerBase()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public

        /// <summary>
        /// Toggles the start/stop state of the controller. 
        /// </summary>
        public virtual void Toggle(bool sync)
        {
            lock (_lock)
            {
                if (State == ControllerState.Polling)
                {
                    Stop(sync);

                    return;
                }

                Start(sync);
            }
        }

        public virtual void Start(bool sync)
        {
            if (_currentRunState == ControllerState.Paused)
            {
                Resume(sync);

                return;
            }
            if (_currentRunState != ControllerState.Stopped)
            {
                return;
            }

            TransitionTo(ControllerState.Polling);
            Run();

            if (sync) WaitForStateSynchronized();
        }

        public virtual void Stop(bool sync)
        {
            if (sync && !(_currentRunState == ControllerState.Polling || _currentRunState == ControllerState.Paused))
            {
                return;
            }

            TransitionTo(ControllerState.Stopped);

            if (sync) WaitForStateSynchronized();
        }

        public virtual void Pause(bool sync)
        {
            if (sync && !(_currentRunState == ControllerState.Polling))
            {
                return;
            }

            TransitionTo(ControllerState.Paused);

            if (sync) WaitForStateSynchronized();
        }

        public virtual void Resume(bool sync)
        {
            if (sync && _currentRunState != ControllerState.Paused)
            {
                return;
            }

            TransitionTo(ControllerState.Polling);

            if (sync) WaitForStateSynchronized();
        }

        /// <summary>
        /// Stops the controller and disposes resources.
        /// </summary>
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        #endregion Public

        #region Protected

        /// <summary>
        /// This method is invoked cyclically while Polling
        /// </summary>
        protected virtual void StatePolling(int interval = 0)
        {
            NextPollingInterval = interval;

            PollingUpdated?.Invoke(this, interval);
        }

        /// <summary>
        /// This method is invoked cyclically while Paused.
        /// </summary>
        protected virtual void StatePaused()
        {

        }

        /// <summary>
        /// This method is invoked once during Stopped State.
        /// </summary>
        protected virtual void StateStopped()
        {

        }

        /// <summary>
        /// This method is invoked after Polling is stopped.
        /// </summary>
        protected virtual void OnPollingTerminated()
        {

        }

        /// <summary>
        /// Called cyclically while waiting for State synchronization. Return true to continue waiting or false to abort. 
        /// </summary>
        /// <returns></returns>
        protected virtual bool StateSynchronizing()
        {
            return true;
        }

        /// <summary>
        /// Waits for the thread to synchronize with the State change.
        /// </summary>
        protected void WaitForStateSynchronized()
        {
            var previousState = _targetRunState;

            while (State != _targetRunState)
            {
                if (!StateSynchronizing())
                {
                    TransitionTo(previousState);

                    return;
                }
            }

            OnStateChanged(previousState, _targetRunState);
        }

        /// <summary>
        /// Stops the controller synchronously and disposes resources.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Dispose managed state (managed objects):
                    // Need to stop the thread in order for the main process to end. 
                    // Otherwise, we will end up with a ghost process running in the 
                    // background and preventing the calling application from closing. 

                    Stop(true);
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                _disposed = true;
            }
        }

        #endregion Protected

        #region Private

        private void Run()
        {
            var run = true;

            new Thread(() =>
            {
                while (run)
                {
                    switch (State)
                    {
                        case ControllerState.Polling:
                            {
                                switch (SubState)
                                {
                                    case ControllerSubState.Invoking:
                                        {
                                            lock (_lock)
                                            {
                                                StatePolling();
                                            }

                                            SubState = ControllerSubState.Sleeping;

                                            break;
                                        }
                                    case ControllerSubState.Sleeping:
                                        {
                                            var sleepMs = 100;
                                            var lookaheadMs = 1.5 * sleepMs;

                                            LastPollingInterval = Math.Max(NextPollingInterval, PollingIntervalMinimum);

                                            if (!_stopWatch.IsRunning)
                                            {
                                                _stopWatch.Restart();
                                            }

                                            if (_stopWatch.ElapsedMilliseconds >= LastPollingInterval || LastPollingInterval <= 0)
                                            {
                                                SubState = ControllerSubState.Invoking;

                                                _stopWatch.Stop();
                                            }
                                            else if (_stopWatch.ElapsedMilliseconds + lookaheadMs < LastPollingInterval)
                                            {
                                                Thread.Sleep(sleepMs);
                                            }

                                            break;
                                        }
                                }

                                break;
                            }

                        case ControllerState.Paused:
                            {
                                while (_targetRunState == ControllerState.Paused)
                                {
                                    lock (_lock)
                                    {
                                        StatePaused();
                                    }
                                }

                                break;
                            }

                        case ControllerState.Stopped:
                            {
                                lock (_lock)
                                {
                                    StateStopped();
                                }

                                run = false;

                                break;
                            }

                        case ControllerState.Unknown:
                            {
                                run = false;

                                break;
                            }

                        default:
                            {
                                throw new Exception($"State {State} encountered.");
                            }
                    }
                }

                lock (_lock)
                {
                    TransitionTo(ControllerState.Stopped);

                    OnPollingTerminated();
                }
            }).Start();
        }

        private void TransitionTo(ControllerState state)
        {
            if (State == state)
            {
                return;
            }

            RequestStateChange(state);

            if (State != _targetRunState)
            {
                State = _targetRunState;
            }
        }

        private void RequestStateChange(ControllerState state)
        {
            if (State == state) return;

            OnStateChanging(state);

            _targetRunState = state;
        }

        private void OnStateChanging(ControllerState targetState)
        {
            StateChanging?.Invoke(this, new StateChangingEventArgs(State, targetState));
        }

        private void OnStateChanged(ControllerState previousState, ControllerState targetState)
        {
            StateChanged?.Invoke(this, new StateChangedEventArgs(previousState, State));
        }

        private ControllerState GetState()
        {
            lock (_lock)
                return _currentRunState;
        }

        private void SetState(ControllerState state)
        {
            lock (_lock)
            {
                ResetSubStateMachine();

                _currentRunState = state;
            }
        }

        private void ResetSubStateMachine()
        {
            SubState = ControllerSubState.Invoking;

            _stopWatch.Stop();
            _stopWatch.Reset();
        }

        private int GetNextInterval()
        {
            lock (_lock)
                return _nextInterval;
        }

        private void SetNextInterval(int interval)
        {
            lock (_lock)
                _nextInterval = interval;
        }

        private int GetLimit()
        {
            lock (_lock)
                return _pollingIntervalMinimum;
        }

        #endregion Private

        #endregion Methods

        #region Nested


        #endregion Nested
    }
}
