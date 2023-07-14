using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;


namespace Essentium3D.Hse240.API.Configurations.Automapper
{
    public static class AutomapperConfiguration
    {
        public static void AddAutomapper(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MaterialManagmentProfile));
            services.AddAutoMapper(typeof(MachineSetupParametersProfile));
            services.AddAutoMapper(typeof(FileManagerProfile));
        }
    }
}
