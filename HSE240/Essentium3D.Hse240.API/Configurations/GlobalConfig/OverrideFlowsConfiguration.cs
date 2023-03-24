using Essentium3D.Internal.Domain.Model.Config;

namespace Essentium3D.Hse240.API.Configurations.GlobalConfig
{
    public static class OverrideFlowsConfiguration
    {
        public static void AddOverrideFlowsVariable(this IServiceCollection services, IConfiguration configuration)
        {
            OverrideFlows config = new OverrideFlows();
            config.Calibration = configuration.GetValue<bool>("OverrideFlows:Calibration");

            services.AddSingleton(config);

        }
    }
}
