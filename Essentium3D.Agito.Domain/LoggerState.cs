using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// As defined by Agito Documentation
    /// LoggerStatus[3]:         
    ///     Logger state:
    ///        0 – Not logging.
    ///        1 – Logging.
    ///        2 – Temporary paused due to not enough space to push next packet.
    /// </summary>
    public enum LoggerState
    {
        NOT_LOGGING = 0,
        LOGGING = 1,
        TEMPORARY_PAUSED = 2
    }
}
