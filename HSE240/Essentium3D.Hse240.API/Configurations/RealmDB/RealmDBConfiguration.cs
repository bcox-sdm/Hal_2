using Essentium3D.Hse.Interfaces;
using Realms;
using Realms.Exceptions;
using System.Text;

namespace Essentium3D.Hse240.API.Configurations.RealmDB
{
    public static class RealmDBConfiguration
    {
        public static void AddRealm(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

           
            services.AddTransient<Realm>(S => {
                string key = configuration.GetValue<string>("Realm:EncryptKey");
                var byteKey = Encoding.ASCII.GetBytes(key);
                var config = new RealmConfiguration("db.realm")
                {
                    EncryptionKey = byteKey
                };
                return Realm.GetInstance(config);
            });
        }
    }
}
