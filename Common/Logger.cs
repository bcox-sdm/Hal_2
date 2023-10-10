using NLog.Config;
using NLog.Targets;
using NLog;

namespace Common
{
    public static class Logger
    {
        private static readonly NLog.Logger _instance = LogManager.GetCurrentClassLogger();

        public static void WriteError(string msg)
        {
            _instance.Error(msg);
        }

        public static void WriteInfo(string msg)
        {
            _instance.Info(msg);
        }

        public static void WriteDebug(string msg)
        {
            _instance.Debug(msg);
        }

        public static void WriteTrace(string msg)
        {
            _instance.Trace(msg);
        }

        public static void ConfigureNlogRecommended(LogLevel level)
        {
            LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
            loggingConfiguration.AddRule(target: new FileTarget("logfile")
            {
                FileName = "Logs\\agitoLog.txt",
                ConcurrentWrites = true,
                KeepFileOpen = false,
                ArchiveAboveSize = 157286400L,
                ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                ArchiveEvery = FileArchivePeriod.Day,
                ArchiveOldFileOnStartup = true,
                ArchiveDateFormat = "yyyy-M-d--hh-mm",
                ArchiveFileName = "Logs\\old_{#}_agitoLog.txt",
                Layout = "${longdate}|${level}|${message}"
            }, minLevel: level, maxLevel: LogLevel.Fatal);
            LogManager.Configuration = loggingConfiguration;
        }
    }
}
