using Essentium3D.Hse240.API.Configurations.CorsPolicy;
using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;
using Essentium3D.Hse240.API.Services;

namespace Essentium3D.Hse240.API.Configurations.grpcService
{
    public static class gRpcConfiguration
    {

        public static void AddgRPCServices(this IServiceCollection services)
        {
            services.AddGrpc(cfg => {
                cfg.Interceptors.Add<ExceptionInterceptor>();
                cfg.EnableDetailedErrors = true;
            });

        }


        public static void AddgRPCServices(this WebApplication app)
        {
            app.MapGrpcService<StartupService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<GeneralService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<MaintenanceService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<PrintService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<MaterialManagmentService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<RecoveryService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<FileManagerService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<AdvanceService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<SnapShotService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGrpcService<FileMetaDataService>().RequireCors(OP => OP.AllAccessEnableLocalHost());
            app.MapGet("/", () => "Service Ok");
        }
    }
}
