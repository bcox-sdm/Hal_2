using Essentium3D.Agito.Domain.Interfaces;
using System;

namespace Essentium3D.Agito.Domain.Utilities
{
    public class ConsoleLogger : ILogger
    {
        /// <summary>
        /// Write the messege line with a Time Stamp
        /// </summary>
        /// <param name="msg"> Message </param>
        public void WriteLine(string msg)
        {
            msg = DateTime.Now + " " + msg;
            Console.WriteLine(msg);
        }
    }
}
