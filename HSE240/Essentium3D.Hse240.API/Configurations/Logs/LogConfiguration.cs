using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;
using log4net.Core;
using NLog;
using NLog.Config;
using NLog.Layouts;
using NLog.Targets;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;

namespace Essentium3D.Hse240.API.Configurations.Logs
{
    public static class LogConfiguration
    {
        public static void AddLogs(this IServiceCollection services, IConfiguration configuration)
        {
            Logger.ConfigureNlogRecommended(NLog.LogLevel.Debug);

            var logSegments = configuration.GetValue<bool>("OverrideFlows:LogSegments");
            if (logSegments)
            {
                var layout = new CsvLayout();
                layout.WithHeader = true; 
                layout.Columns.Add(new CsvColumn() {
                 Name="Date",
                 Layout= "${longdate}"
                });
                layout.Columns.Add(new CsvColumn()
                {
                    Name = "File",
                    Layout = "${event-properties:File}"
                });
                layout.Columns.Add(new CsvColumn()
                {
                    Name = "SegmentId",
                    Layout = "${event-properties:Segmentid}"
                });
                layout.Columns.Add(new CsvColumn()
                {
                    Name = "CodeLine",
                    Layout = "${event-properties:CodeLine}"
                });
                layout.Columns.Add(new CsvColumn()
                {
                    Name = "Message",
                    Layout = "${message}"
                });

                LogManager.Configuration.AddRule(target: new FileTarget("Segmentlogfile")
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
                    Layout = layout,
                }, minLevel: NLog.LogLevel.Trace, maxLevel: NLog.LogLevel.Trace, loggerNamePattern: "Essentium3D.Hse.Models.HseBase");
            }

        }
    }
}
