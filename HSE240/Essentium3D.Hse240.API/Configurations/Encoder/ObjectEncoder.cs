using Essentium3D.Hse240.API.Services.FileManager;
using Essentium3D.Internal.Domain.Interfaces.Utils;
using Essentium3D.Internal.Domain.Utils;

namespace Essentium3D.Hse240.API.Configurations.Encoder
{
    public static class ObjectEncoder
    {
        public static void AddgObjectEncoder(this IServiceCollection services, IConfiguration configuration)
        {
            string key = configuration.GetValue<string>("EncryptValues:Key");
            string IV = configuration.GetValue<string>("EncryptValues:IV");
            services.AddScoped<IObjectEncoder<FileInnerDetails>, ObjectEncoder<FileInnerDetails>>(x=> new ObjectEncoder<FileInnerDetails>(key, IV));
        }
    }
}
