using Microsoft.AspNetCore.Cors.Infrastructure;

namespace Essentium3D.Hse240.API.Configurations.CorsPolicy
{
    public static class CorsPolicyConfiguration
    {
        private const string _localHost = "http://localhost:3000";
        private  const string _POLICYNAME = "LOCAL_ALLOW_ALL";
        public static void AllAccessEnableLocalHost(this CorsPolicyBuilder corsPolicyBuilder)
        {
            corsPolicyBuilder.WithOrigins(_localHost).AllowCredentials().AllowAnyHeader().AllowAnyMethod();
        }

        public static void AddCorsServices(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(name: _POLICYNAME,
                                  policy =>
                                  {
                                      policy.AllAccessEnableLocalHost();
                                  });
            });

        }
    }
}
