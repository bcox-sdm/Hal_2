using Essentium3D.Support.Enumerations;
using System;

namespace Essentium3D.Support.Models
{
    public class StateChangedEventArgs : EventArgs
    {
        #region Properties

        public ControllerState PreviousState { get; private set; }

        public ControllerState CurrentState { get; private set; }

        #endregion Properties

        #region Constructor

        public StateChangedEventArgs(ControllerState previousState, ControllerState currentState)
        {
            PreviousState = previousState;
            CurrentState = currentState;
        }

        #endregion Constructor
    }
}
