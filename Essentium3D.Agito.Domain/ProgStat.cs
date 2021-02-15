using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Contains the meaning of the ProgStatAll Mneumonic
    /// </summary>
    public enum ProgStat
    {
        [Description("No user program in the controller")] 
        NO_USER_PROGRAMS = -1,
        [Description("No user program thread is running")]
        NOT_RUNNING = 0,
        [Description("At least one user program thread is running")]
        RUNNING = 1,
        [Description("At least one user program thread halted due to error")]
        ERROR = 2
    }
}
