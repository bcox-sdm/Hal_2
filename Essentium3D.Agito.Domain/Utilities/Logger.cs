using System;

namespace Essentium3D.Agito.Domain.Utilities
{
    /// <summary>
    /// Class <c>Logger</c> is used to write formated messages to the console or to a file
    /// </summary>
    public static class Logger
    {
        static string locker = "lock";
        /// <summary>
        /// Write the messege line with a Time Stamp
        /// </summary>
        /// <param name="msg"> Message </param>
        public static void WriteLine(string msg)
        {
            lock (locker)
            {
                msg = DateTime.Now + " " + msg;
                Console.WriteLine(msg);
            }
        }

        
        public static void ClearLastLine()
        {
            /*
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, Console.CursorTop - 1);
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, currentLineCursor - 1);
            */
        }
    }
}