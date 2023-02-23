using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;
using Serilog;

namespace Essentium3D.Hse240.API.Configurations.Logs
{
    public static class SerilogConfiguration
    {
        public static void AddgSerilog(this IServiceCollection services)
        {
            Log.Logger = new LoggerConfiguration()
              .MinimumLevel.Warning()
              .WriteTo.File("Logs\\logfile.log", rollingInterval: RollingInterval.Hour)
              .CreateLogger();
          

        }
    }
}
