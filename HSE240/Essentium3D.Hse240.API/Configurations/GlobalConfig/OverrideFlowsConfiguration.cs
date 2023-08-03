using Essentium3D.Internal.Domain.Model.Config;

namespace Essentium3D.Hse240.API.Configurations.GlobalConfig
{
    public static class OverrideFlowsConfiguration
    {
        public static void AddOverrideFlowsVariable(this IServiceCollection services, IConfiguration configuration)
        {
            OverrideFlows config = new OverrideFlows();
            config.EmulationFLows = configuration.GetValue<bool>("OverrideFlows:EmulationFLows");
            config.SerialPwmDeviceV1 = configuration.GetValue<bool>("OverrideFlows:SerialPwmDeviceV1");
            services.AddSingleton(config);

        }
    }
}
