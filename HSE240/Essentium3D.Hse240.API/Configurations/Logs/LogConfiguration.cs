using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse240.API.Configurations.grpcService.Interceptors;

namespace Essentium3D.Hse240.API.Configurations.Logs
{
    public static class LogConfiguration
    {
        public static void AddgSerilog(this IServiceCollection services)
        {
          
            Logger.ConfigureNlogRecommended(NLog.LogLevel.Trace);

            
        }
    }
}
