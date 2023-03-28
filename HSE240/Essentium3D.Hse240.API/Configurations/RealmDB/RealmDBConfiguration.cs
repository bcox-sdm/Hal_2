using Essentium3D.Hse.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Repository;
using Microsoft.Extensions.DependencyInjection;
using Realms;
using Realms.Exceptions;
using System.Diagnostics;
using System.Text;
using Essentium3D.Storage.Model.MaterialManagment;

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
                var files = Directory.GetFiles(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), "db.realm");
                var config = new RealmConfiguration(files[0])
                {
                    EncryptionKey = byteKey,
                    SchemaVersion = 40
                   
                    
                };
                return Realm.GetInstance(config);
            });

            //Repositories
            services.AddTransient<IRepository<LastExecutedStatus>, GenericRepository<LastExecutedStatus>>();
            services.AddTransient<IRepository<MaintenanceModeTable>, GenericRepository<MaintenanceModeTable>>();
            services.AddTransient<IRepository<PreHeatRanges>, GenericRepository<PreHeatRanges>>();
            services.AddTransient<IRepository<BedSetup>, GenericRepository<BedSetup>>();
            services.AddTransient<IRepository<ChamberSetup>, GenericRepository<ChamberSetup>>();
            services.AddTransient<IRepository<HeadSetup>, GenericRepository<HeadSetup>>();
            services.AddTransient<IRepository<Nozzle>, GenericRepository<Nozzle>>();
            services.AddTransient<IRepository<Material>, GenericRepository<Material>>();
        }
    }
}
