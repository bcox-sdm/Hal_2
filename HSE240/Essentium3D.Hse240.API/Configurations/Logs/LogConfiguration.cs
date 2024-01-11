using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;
using NLog;
using NLog.Config;
using NLog.Extensions.Logging;
using NLog.Layouts;
using NLog.Targets;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;
using LogLevel = NLog.LogLevel;

namespace Essentium3D.Hse240.API.Configurations.Logs
{
    public static class LogConfiguration
    {
        public static void AddLogs(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                loggingBuilder.AddNLog();
            });

            var logSegments = configuration.GetValue<bool>("OverrideFlows:LogSegments");


            NLog.LogManager.Setup().LoadConfiguration(builder =>
            {
#if DEBUG
                builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info).WriteToConsole();
#endif
                //Log All without Events
                builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info)
                                   .FilterDynamicIgnore(EvInfo => EvInfo.CallerClassName is not null 
                                                                        || EvInfo.CallerClassName?.Contains("Model_gRPC_Event_Bridge") == true
                                                                        || EvInfo.CallerClassName?.Contains("CommonApp.Events") == true
                                                                        || EvInfo.CallerClassName?.Contains("Common.Events") == true
                                                                        || EvInfo.CallerClassName?.Contains("Common.GatedEvent") == true
                                                                        || (EvInfo.CallerClassName?.Contains("Essentium3D.Hse240.API.Services.StartupService") == true && EvInfo.CallerMemberName?.Contains("MoveNext") == true)
                                                                        )
                                   .WriteTo(new FileTarget("logfile")
                                   {
                                       FileName = "Logs\\controllerLog.txt",
                                       ConcurrentWrites = true,
                                       KeepFileOpen = false,
                                       ArchiveAboveSize = 157286400L,
                                       ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                                       ArchiveEvery = FileArchivePeriod.Day,
                                       ArchiveOldFileOnStartup = true,
                                       ArchiveDateFormat = "yyyy-M-d--hh-mm",
                                       ArchiveFileName = "Logs\\old_{#}_controllerLog.txt",
                                       Layout = "${longdate}|${level}|${message}"
                                   });
                //Log Events
                builder.ForLogger().FilterMinLevel(NLog.LogLevel.Info)
                                    .FilterDynamicIgnore(EvInfo => string.IsNullOrEmpty(EvInfo.CallerClassName) || (!EvInfo.CallerClassName?.Contains("Model_gRPC_Event_Bridge") == true
                                                                        && !EvInfo.CallerClassName?.Contains("CommonApp.Events") == true
                                                                        && !EvInfo.CallerClassName?.Contains("Common.Events") == true
                                                                        && !EvInfo.CallerClassName?.Contains("Common.GatedEvent") == true)
                                                                         )
                                    .WriteTo(new FileTarget("logfileEvents")
                                    {
                                        FileName = "Logs\\EventsLog.txt",
                                        ConcurrentWrites = true,
                                        KeepFileOpen = false,
                                        ArchiveAboveSize = 157286400L,
                                        ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                                        ArchiveEvery = FileArchivePeriod.Day,
                                        ArchiveOldFileOnStartup = true,
                                        ArchiveDateFormat = "yyyy-M-d--hh-mm",
                                        ArchiveFileName = "Logs\\old_{#}_EventsLog.txt",
                                        Layout = "${longdate}|${level}|${message}"
                                    });


                // LogSmartFeeder 
                builder.ForLogger().FilterMinLevel(NLog.LogLevel.Debug)
                       .FilterDynamicIgnore(EvInfo => string.IsNullOrEmpty(EvInfo.CallerClassName) || !EvInfo.CallerClassName?.Contains("Essentium3D.SmartFeeder.Models.ClearCoreSmartFeeder") == true)
                       .WriteTo(new FileTarget("SmartFeederLog")
                       {
                           FileName = "Logs\\SmartFeederLog.txt",
                           ConcurrentWrites = true,
                           KeepFileOpen = false,
                           ArchiveAboveSize = 157286400L,
                           ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                           ArchiveEvery = FileArchivePeriod.Day,
                           ArchiveOldFileOnStartup = true,
                           ArchiveDateFormat = "yyyy-M-d--hh-mm",
                           ArchiveFileName = "Logs\\old_{#}_SmartFeederLog.txt",
                       });


                builder.ForLogger().FilterMinLevel(NLog.LogLevel.Trace)
                    .FilterDynamicIgnore(EvInfo => string.IsNullOrEmpty(EvInfo.CallerClassName) || !EvInfo.CallerClassName?.Contains("Essentium3D.SmartFeeder.Models.ClearCoreSmartFeeder") == true)
                    .WriteTo(new FileTarget("SmartFeederLogTrace")
                    {
                        FileName = "Logs\\SmartFeederLogTrace.txt",
                        ConcurrentWrites = true,
                        KeepFileOpen = false,
                        ArchiveAboveSize = 157286400L,
                        ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                        ArchiveEvery = FileArchivePeriod.Day,
                        ArchiveOldFileOnStartup = true,
                        ArchiveDateFormat = "yyyy-M-d--hh-mm",
                        ArchiveFileName = "Logs\\old_{#}_SmartFeederLogTrace.txt",
                    });



                //Log Segments
                //if (logSegments)
                //{
                //    var layout = new CsvLayout();
                //    layout.WithHeader = true;
                //    layout.Columns.Add(new CsvColumn()
                //    {
                //        Name = "Date",
                //        Layout = "${longdate}"
                //    });
                //    layout.Columns.Add(new CsvColumn()
                //    {
                //        Name = "File",
                //        Layout = "${event-properties:File}"
                //    });
                //    layout.Columns.Add(new CsvColumn()
                //    {
                //        Name = "SegmentId",
                //        Layout = "${event-properties:Segmentid}"
                //    });
                //    layout.Columns.Add(new CsvColumn()
                //    {
                //        Name = "CodeLine",
                //        Layout = "${event-properties:CodeLine}"
                //    });
                //    layout.Columns.Add(new CsvColumn()
                //    {
                //        Name = "Message",
                //        Layout = "${message}"
                //    });

                //    builder.ForLogger().FilterMinLevel(NLog.LogLevel.Trace)
                //    .FilterDynamicIgnore(EvInfo => !EvInfo.CallerClassName?.Contains("Essentium3D.Hse.Models.HseBase") == true && EvInfo.CallerMemberName != "FillBuffer")
                //    .WriteTo(new FileTarget("Segmentlogfile")
                //    {
                //        FileName = "Logs\\DebugSegmentagitoLog.txt",
                //        ConcurrentWrites = true,
                //        KeepFileOpen = false,
                //        ArchiveAboveSize = 157286400L,
                //        ArchiveNumbering = ArchiveNumberingMode.DateAndSequence,
                //        ArchiveEvery = FileArchivePeriod.Day,
                //        ArchiveOldFileOnStartup = true,
                //        ArchiveDateFormat = "yyyy-M-d--hh-mm",
                //        ArchiveFileName = "Logs\\old_{#}_DebugSegmentagitoLog.txt",
                //        Layout = layout,
                //    });
                //}
            });

        }
    }
}
