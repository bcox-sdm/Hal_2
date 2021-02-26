using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Contains the Thread States of the user program
    /// </summary>
    public enum ThreadState
    {
        NoUProg = -1,
        Halted = 0,
        Running = 1
    }
}
