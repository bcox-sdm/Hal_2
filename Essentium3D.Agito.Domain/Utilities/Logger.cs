using Essentium3D.Agito.Domain.Interfaces;

namespace Essentium3D.Agito.Domain.Utilities
{
    /// <summary>
    /// Class <c>Logger</c> is used to write formatted messages to the console or to a file
    /// </summary>
    public static class Logger
    {
        public static ILogger Instance = new ConsoleLogger();

        public static void WriteLine(string msg)
        {
            Instance?.WriteLine(msg);
        }
    }
}