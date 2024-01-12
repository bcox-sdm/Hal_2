using Common.Events;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API;
using Essentium3D.Hse240.API.Configurations.Automapper;
using Essentium3D.Hse240.API.Configurations.CorsPolicy;
using Essentium3D.Hse240.API.Configurations.DB;
using Essentium3D.Hse240.API.Configurations.GlobalConfig;
using Essentium3D.Hse240.API.Configurations.grpcService;
using Essentium3D.Hse240.API.Configurations.Logs;
using Essentium3D.Hse240.API.Configurations.Observables;
using Essentium3D.Hse240.API.Configurations.Printer;
using Essentium3D.Hse240.API.Configurations.Encoder;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Services.EventProcessors;
using Essentium3D.Storage.Context;
using Microsoft.EntityFrameworkCore;


IHost app = InitialConfiguration.GetHost(args, InitialConfiguration.GetBuilder(args));
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PrinterDBContext>();
    db.Database.Migrate();
}
app.Run();


namespace Essentium3D.Hse240.API
{
    public static class InitialConfiguration
    {
        public static IHost GetHost(string[] args, WebApplicationBuilder builder)
        {
            var app = builder.Build();
            
           
           // Configure the HTTP request pipeline.
            app.AddgRPCServices();
            app.UseCors();

            //create instacen of CriticalEventProcessor
            app.Services.GetService<IProduct>();


            var service = app.Services.GetService<AllEventsProcessor>();
            var serviceVacuum = app.Services.GetService<VacuumService>();
            var serviceLight = app.Services.GetService<LightService>();
            var serviceStatusLight = app.Services.GetService<StateLightsService>();


            var collection = app.Services.GetService<ObserversList>();
            if (Hse240.Models.Hse240.Bridge is not null)
             Hse240.Models.Hse240.Bridge.EventObserver = collection.GetObserver<EventsMsg>();

            return app;
        }

        public static WebApplicationBuilder GetBuilder(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            // Additional configuration is required to successfully run gRPC on macOS.
            // For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682

            // Add services to the container.
            builder.Services.AddDBContext(builder.Configuration);
            builder.Services.AddgRPCServices();
            builder.Services.AddPrinterHandlers(builder.Configuration);
            builder.Services.AddCorsServices();
            builder.Services.AddObservables();
            builder.Services.AddLogs(builder.Configuration);
            builder.Services.AddAutomapper();
            builder.Services.AddOverrideFlowsVariable(builder.Configuration);
            builder.Services.AddgObjectEncoder(builder.Configuration);
            
            builder.Services.AddWindowsService();
           
            //builder.Services.AddHostedService<DummyWorker>();
            return builder;
        }
    }
}