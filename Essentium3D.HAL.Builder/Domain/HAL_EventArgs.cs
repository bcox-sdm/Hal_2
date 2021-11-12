using Essentium3D.HAL.Builder.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Domain
{
    public class HAL_EventArgs : EventArgs
    {
        #region Properties
        
        public HSE_Events Event { get; }
        public string Location { get; }
        public string Message { get; }
     
        #endregion Properties

        #region Constructor
        
        public HAL_EventArgs(HSE_Events events)
        {
            Event = events;
        }

        public HAL_EventArgs(HSE_Events events, string location) : this(events)
        {
            Location = location;
        }

        public HAL_EventArgs(HSE_Events events, string location, string message) : this(events, location)
        {
            Message = message;
        }

        #endregion Constructor
    }
}
