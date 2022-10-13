using Essentium3D.Agito.Domain.Interfaces;

namespace Essentium3D.Agito.Domain.Utilities
{
    /// <summary>
    /// Class <c>Logger</c> is used to write formatted messages to the console or to a file
    /// </summary>
    public static class Logger
    {
        public static ILogger Instance = new ConsoleLogger();

        public static int LogLevel = 4;

        public static void WriteLine(string msg)
        {
            Instance?.WriteLine(msg);
        }

        public static void WriteError(string msg)
        {
            if(LogLevel > 1)
            {
                WriteLine("=>ERROR: " + msg);
            }
        }

        public static void WriteWarning(string msg)
        {
            if (LogLevel > 2)
            {
                WriteLine("==>WARNING: " + msg);
            }
        }

        public static void WriteDebug(string msg)
        {
            if (LogLevel > 3)
            {
                WriteLine("===>DEBUG: " + msg);
            }
        }
    }
}