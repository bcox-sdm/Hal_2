using AAComm.Services;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Subscribe to this event to receive notifications when Parameter values are out of limits.
        /// </summary>
        public event EventHandler<AgitoWrapperEventArgs> ParameterLimitsEvent;

        /// <summary>
        /// Event Handler 
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnParametersLimitsEvent(AgitoWrapperEventArgs args)
        {
            ParameterLimitsEvent?.Invoke(this, args);
        }



    }
}
