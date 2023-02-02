using Microsoft.AspNetCore.Cors.Infrastructure;

namespace Essentium3D.Hse240.API.Configurations.CorsPolicy
{
    public static class CorsPolicyConfiguration
    {
        private static string _localHost = "http://localhost:3000";
        public static void AllAccessEnableLocalHost(this CorsPolicyBuilder corsPolicyBuilder)
        {
            corsPolicyBuilder.WithOrigins(_localHost).AllowCredentials().AllowAnyHeader().AllowAnyMethod();
        }
    }
}
