using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;
using log4net.Core;
using NLog;
using NLog.Config;
using NLog.Targets;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;

namespace Essentium3D.Hse240.API.Configurations.Logs
{
    public static class LogConfiguration
    {
        public static void AddgSerilog(this IServiceCollection services)
        {
            Logger.ConfigureNlogRecommended(NLog.LogLevel.Debug);

            LogManager.Configuration.AddRule( target: new FileTarget("Segmentlogfile")
            {
                FileName = "Logs\\DebugSegmentagitoLog.txt",
                ConcurrentWrites = true,
                KeepFileOpen = false,
                ArchiveAboveSize = 157286400L,
                ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                ArchiveEvery = FileArchivePeriod.Day,
                ArchiveOldFileOnStartup = true,
                ArchiveDateFormat = "yyyy-M-d--hh-mm",
                ArchiveFileName = "Logs\\old_{#}_DebugSegmentagitoLog.txt",
                Layout = "${longdate}|${level}|${message}"
            },minLevel: NLog.LogLevel.Trace  , maxLevel: NLog.LogLevel.Trace, loggerNamePattern: "Essentium3D.Hse.Models.HseBase");
            

        }
    }
}
