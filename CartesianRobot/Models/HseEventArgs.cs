using Essentium3D.Hse.Enumerations;
using System;

namespace Essentium3D.Hse.Models
{
    public class HseEventArgs : EventArgs
    {
        #region Properties

        public Events Event { get; }
        public string Location { get; }
        public string Message { get; }

        #endregion Properties

        #region Constructor

        public HseEventArgs(Events events)
        {
            Event = events;
        }

        public HseEventArgs(Events events, string location) : this(events)
        {
            Location = location;
        }

        public HseEventArgs(Events events, string location, string message) : this(events, location)
        {
            Message = message;
        }

        #endregion Constructor
    }
}
