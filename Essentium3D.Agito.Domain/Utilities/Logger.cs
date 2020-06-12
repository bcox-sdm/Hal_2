using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Utilities
{
    /// <summary>
    /// Class <c>Logger</c> is used to write formated messages to the console or to a file
    /// </summary>
    public static class Logger
    {
        /// <summary>
        /// Write the messege line with a Time Stamp
        /// </summary>
        /// <param name="msg"> Message </param>
        /// <param name="debugMode"> True to use Debug.WriteLine or False for Console.WriteLine</param>
        public static void WriteLine(string msg, bool debugMode = false)
        {
            msg = DateTime.Now + " " + msg;
            if (debugMode)
                Debug.WriteLine(msg);
            else
                Console.WriteLine(msg);
        }

    }
}
