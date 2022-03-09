using Essentium3D.Support.Enumerations;
using System;

namespace Essentium3D.Support.Models
{
    public class StateChangingEventArgs : EventArgs
    {
        #region Properties

        public ControllerState CurrentState { get; private set; }

        public ControllerState TargetState { get; private set; }

        #endregion Properties

        #region Constructor

        public StateChangingEventArgs(ControllerState currentState, ControllerState targetState)
        {
            CurrentState = currentState;
            TargetState = targetState;
        }

        #endregion Constructor
    }
}
