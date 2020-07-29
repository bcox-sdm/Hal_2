using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// As defined in Agito documentation         
    /// 0: FULL_PAUSE Logger halts(paused) when the Logger FIFO is too full.
    /// 1: OVERWRITE_OLD Logger overwrites old packets.
    /// </summary>
    public enum LoggerMode
    {
        FULL_PAUSE = 0,
        OVERWRITE_OLD = 1
    }
}
