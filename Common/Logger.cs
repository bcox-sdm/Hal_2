using NLog.Config;
using NLog.Targets;
using NLog;
using System.Globalization;
using System.Diagnostics;

namespace Common
{
    public static class Logger
    {
        private static readonly NLog.Logger _instance = LogManager.GetCurrentClassLogger();

        private static LogEventInfo GetEventInfo(LogLevel level, string msg) {
            var trace = new StackTrace().GetFrame(2);
            var methodInfo = new StackTrace().GetFrame(2).GetMethod();
            var className = methodInfo.ReflectedType.FullName;
            var logEventInfo = LogEventInfo.Create(LogLevel.Info, "Common.Logger", CultureInfo.InvariantCulture, className+ " ::: "+ methodInfo.Name + " ::: " + msg, null);
            logEventInfo.SetCallerInfo(className, methodInfo.Name, trace.GetFileName(), trace.GetFileLineNumber());
            return logEventInfo;
        }
        public static void WriteError(string msg)
        {
            
            var logEventInfo = GetEventInfo(LogLevel.Error, msg);
            _instance.Log(logEventInfo);
            
        }

        public static void WriteInfo(string msg)
        {
            var logEventInfo = GetEventInfo(LogLevel.Info, msg);
            _instance.Log(logEventInfo);
           // _instance.Info(msg);
        }

        public static void WriteDebug(string msg)
        {
            var logEventInfo = GetEventInfo(LogLevel.Debug, msg);
            _instance.Log(logEventInfo);
            //_instance.Debug(msg);
        }

        public static void WriteTrace(string msg)
        {
            var logEventInfo = GetEventInfo(LogLevel.Trace, msg);
            _instance.Log(logEventInfo);
           // _instance.Trace(msg);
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
