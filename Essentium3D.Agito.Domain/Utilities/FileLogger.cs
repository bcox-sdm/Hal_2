using Essentium3D.Agito.Domain.Interfaces;
using System;
using System.Diagnostics;
using System.IO;

namespace Essentium3D.Agito.Domain.Utilities
{
    public class FileLogger : ILogger
    {
        private string _fileName;

        public FileLogger(string fileName = "agitoLog.txt", string logPath = "Logs")
        {
            Directory.CreateDirectory(logPath);

            _fileName = $@"{logPath}\{fileName}";

            if (File.Exists(_fileName))
            {
                // delete old file before move
                if (File.Exists($@"{logPath}\old_{fileName}"))
                {
                    File.Delete($@"{logPath}\old_{fileName}");
                }

                // move previous file to old
                File.Move(_fileName, $@"{logPath}\old_{fileName}");
            }
        }

        /// <summary>
        /// Write the messege line with a Time Stamp
        /// </summary>
        /// <param name="msg"> Message </param>
        public void WriteLine(string msg)
        {
            msg = DateTime.Now + " " + msg;
            Trace.WriteLine(msg);
            lock (_fileName)
            {
                //_logFile.WriteLine(msg);
                File.AppendAllText(_fileName, msg + "\n");
            }
        }
    }
}
